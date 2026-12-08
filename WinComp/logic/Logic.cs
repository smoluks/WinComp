using System.Diagnostics;
using Blake3;
using WinComp.dto;
using WinComp.helpers;

namespace WinComp.logic
{
    public sealed class ScanResult
    {
        public int ProcessedFiles { get; internal set; }
        public int FoundToDelete { get; internal set; }
        public List<string> Errors { get; } = new List<string>();
    }

    public static class Logic
    {
        private const long StatusIntervalMs = 100;

        /// <summary>
        /// How many files are hashed at the same time (on SSD and network drives; hard disks are read by one thread).
        /// </summary>
        internal static int MaxParallelism { get; set; } = Math.Clamp(Environment.ProcessorCount, 1, 8);

        /// <summary>
        /// Returns a description of the problem if the folders can't be scanned together, otherwise null.
        /// The clearing folder must not overlap any reference folder: otherwise files would be compared with themselves.
        /// </summary>
        public static string? ValidateFolders(string pathToClear, IEnumerable<string> pathsToCompare)
        {
            if (string.IsNullOrWhiteSpace(pathToClear))
                return "Clearing folder is not selected";

            if (!Directory.Exists(pathToClear))
                return $"Folder {pathToClear} doesn't exist";

            foreach (var pathToCompare in pathsToCompare)
            {
                if (!Directory.Exists(pathToCompare))
                    return $"Folder {pathToCompare} doesn't exist";

                if (FileHelper.FoldersOverlap(pathToClear, pathToCompare))
                    return $"Reference folder {pathToCompare} overlaps the clearing folder {pathToClear}";
            }

            return null;
        }

        public static Task<ScanResult> ProcessAsync(
            string pathToClear,
            IEnumerable<string> pathsToCompare,
            Action<FileDto> addToDeleteList,
            Action<int>? setProgressBar,
            Action<string>? setStatus,
            CancellationToken ct)
        {
            var references = pathsToCompare.ToList();

            var error = ValidateFolders(pathToClear, references);
            if (error != null)
                throw new ArgumentException(error);

            return Task.Run(() => Process(pathToClear, references, addToDeleteList, setProgressBar, setStatus, ct), ct);
        }

        /// <summary>
        /// Search works in stages, every stage drops files that surely have no duplicates:
        /// 1. files are grouped by size: a file with a unique size can't have a copy;
        /// 2. the rest are grouped by a quick hash of the head and the tail of the file;
        /// 3. the rest are grouped by the hash of the whole content.
        /// Every file is read completely at most once, files are hashed in parallel.
        /// </summary>
        internal static ScanResult Process(
            string pathToClear,
            IReadOnlyList<string> pathsToCompare,
            Action<FileDto> addToDeleteList,
            Action<int>? setProgressBar,
            Action<string>? setStatus,
            CancellationToken ct)
        {
            var result = new ScanResult();
            var progress = new ProgressReporter(setProgressBar, setStatus);

            // hard disks are slower with parallel reading: the head jumps between files
            int parallelism = DriveHelper.AnyOnRotationalDrive(pathsToCompare.Append(pathToClear)) ? 1 : MaxParallelism;

            //--- 1. enumerate files ---
            var files = new List<FileDto>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var pathToCompare in pathsToCompare)
            {
                foreach (var entry in FileHelper.EnumerateFiles(pathToCompare, result.Errors.Add))
                {
                    ct.ThrowIfCancellationRequested();

                    // nested or repeated reference folders give the same file twice
                    if (entry.Length > 0 && seen.Add(entry.Path))
                        files.Add(new FileDto(entry.Path, entry.Length) { IsReference = true, Order = files.Count });

                    progress.ReportStatus($"Looking for files: {files.Count} found, {pathToCompare}");
                }
            }

            int clearingCount = 0;
            foreach (var entry in FileHelper.EnumerateFiles(pathToClear, result.Errors.Add))
            {
                ct.ThrowIfCancellationRequested();
                clearingCount++;

                if (entry.Length == 0)
                {
                    var emptyFileDto = new EmptyFileDto(entry.Path);
                    emptyFileDto.AllowDelete();
                    addToDeleteList(emptyFileDto);
                    result.FoundToDelete++;
                }
                else
                {
                    files.Add(new FileDto(entry.Path, entry.Length) { Order = files.Count });
                }

                progress.ReportStatus($"Looking for files: {files.Count} found, {pathToClear}");
            }

            result.ProcessedFiles = files.Count(x => x.IsReference) + clearingCount;

            //--- 2. same size ---
            var candidates = KeepPossibleDuplicates(files.GroupBy(x => x.Length));

            //--- 3. same quick hash ---
            int quickDone = 0;
            int quickTotal = candidates.Count;
            HashFiles(candidates, parallelism, result, ct, file =>
            {
                file.QuickHash = HashHelper.CalculatePartialHash(file.Path, out bool isComplete);
                if (isComplete)
                    file.FullHash = file.QuickHash; // small file was read completely
            }, file =>
            {
                int done = Interlocked.Increment(ref quickDone);
                progress.Report(Scale(done, quickTotal, 0, 20), $"Quick check: file {done} of {quickTotal}");
            });

            candidates = KeepPossibleDuplicates(candidates
                .Where(x => x.QuickHash != null)
                .GroupBy(x => (x.Length, x.QuickHash!.Value)));

            //--- 4. same full hash ---
            var toHash = candidates.Where(x => x.FullHash == null).ToList();
            long bytesTotal = toHash.Sum(x => x.Length);
            long bytesDone = 0;
            int fullDone = 0;
            HashFiles(toHash, parallelism, result, ct, file =>
            {
                file.FullHash = HashHelper.CalculateFileHash(file.Path, ct);
            }, file =>
            {
                long bytes = Interlocked.Add(ref bytesDone, file.Length);
                int done = Interlocked.Increment(ref fullDone);
                progress.Report(Scale(bytes, bytesTotal, 20, 100), $"Comparing content: file {done} of {toHash.Count}");
            });

            var groups = candidates
                .Where(x => x.FullHash != null)
                .GroupBy(x => (x.Length, x.FullHash!.Value));

            //--- 5. in every group keep the first file, the rest files from the clearing folder are duplicates ---
            var duplicates = new List<FileDto>();
            foreach (var group in groups)
            {
                var ordered = group.OrderBy(x => x.Order).ToList();
                var original = ordered[0];
                foreach (var file in ordered.Skip(1).Where(x => !x.IsReference))
                {
                    file.AddDuplicate(original);
                    file.AllowDelete();
                    duplicates.Add(file);
                }
            }

            foreach (var file in duplicates.OrderBy(x => x.Order))
            {
                addToDeleteList(file);
                result.FoundToDelete++;
            }

            progress.Report(100, $"Processed {result.ProcessedFiles} files", force: true);
            return result;
        }

        /// <summary>
        /// Keeps only groups that have at least two files and at least one of them is from the clearing folder.
        /// </summary>
        private static List<FileDto> KeepPossibleDuplicates<TKey>(IEnumerable<IGrouping<TKey, FileDto>> groups)
        {
            var result = new List<FileDto>();
            foreach (var group in groups)
            {
                var list = group.ToList();
                if (list.Count >= 2 && list.Any(x => !x.IsReference))
                    result.AddRange(list);
            }

            return result;
        }

        /// <summary>
        /// Runs <paramref name="hash"/> for every file in parallel. A file that can't be read is reported and skipped:
        /// its hash stays null, so it never becomes a duplicate or an original.
        /// </summary>
        private static void HashFiles(List<FileDto> files, int parallelism, ScanResult result, CancellationToken ct, Action<FileDto> hash, Action<FileDto> done)
        {
            var options = new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = parallelism };

            // big files first: otherwise the last big file is often hashed by one thread while the others wait
            var ordered = files.OrderByDescending(x => x.Length).ToList();

            Parallel.ForEach(ordered, options, file =>
            {
                try
                {
                    hash(file);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    file.QuickHash = null;
                    file.FullHash = null;
                    lock (result.Errors)
                        result.Errors.Add($"{file.Path}: {ex.Message}");
                }

                done(file);
            });
        }

        private static int Scale(long current, long total, int from, int to)
        {
            return from + GetProgress(current, total) * (to - from) / 100;
        }

        internal static int GetProgress(long currentCount, long totalCount)
        {
            if (totalCount <= 0)
                return 100;

            return (int)Math.Clamp(currentCount * 100 / totalCount, 0, 100);
        }

        /// <summary>
        /// Limits the number of UI updates. Thread safe.
        /// </summary>
        private sealed class ProgressReporter(Action<int>? setProgressBar, Action<string>? setStatus)
        {
            private readonly Stopwatch _sw = Stopwatch.StartNew();
            private readonly object _lock = new();
            private int _lastPercent = -1;
            private long _lastStatusMs = long.MinValue;

            public void Report(int percent, string status, bool force = false)
            {
                lock (_lock)
                {
                    if (percent != _lastPercent)
                    {
                        _lastPercent = percent;
                        setProgressBar?.Invoke(percent);
                    }

                    ReportStatusLocked(status, force);
                }
            }

            public void ReportStatus(string status)
            {
                lock (_lock)
                    ReportStatusLocked(status, false);
            }

            private void ReportStatusLocked(string status, bool force)
            {
                long now = _sw.ElapsedMilliseconds;
                if (force || now - _lastStatusMs >= StatusIntervalMs)
                {
                    _lastStatusMs = now;
                    setStatus?.Invoke(status);
                }
            }
        }
    }
}
