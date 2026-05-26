using Blake3;
using WinComp.dto;
using WinComp.helpers;

namespace WinComp.logic
{
    internal static class Logic
    {
        internal static async Task ProcessAsync(
            string pathToClear,
            IEnumerable<string> pathsToCompare,
            Action<FileDto> AddToDeleteList,
            Action<int> SetProgressBar,
            Action<string> SetStatus,
            CancellationToken ct)
        {
            await Task.Run(() =>
            {
                //--- cache files from clearing folder ---
                var filesCache = new Dictionary<Hash, List<FileDto>>();
                foreach (var pathToCompare in pathsToCompare)
                {
                    GetReferenceFilesCache(filesCache, pathToCompare, SetProgressBar, SetStatus, ct);
                }

                GetClearingFilesCache(filesCache, pathToClear, AddToDeleteList, SetProgressBar, SetStatus, ct);
            }, ct);
        }

        private static void GetReferenceFilesCache(
                Dictionary<Hash, List<FileDto>> filesHashSet,
                string pathToCompare,
                Action<int> SetProgressBar,
                Action<string> SetStatus,
                CancellationToken ct)
        {
            int count = FileHelper.GetFilesCount(pathToCompare);

            int i = 0;
            foreach (string filePath in FileHelper.GetFiles(pathToCompare))
            {
                ct.ThrowIfCancellationRequested();

                //update status bar
                SetProgressBar(GetProgress(++i, count));
                SetStatus($"Processing file {i} of {count}, folder {pathToCompare}");

                var info = new FileInfo(filePath);
                if (info.Length == 0)
                {
                    continue;
                }

                var hash = HashHelper.CalculateFileHash(filePath);
                var dto = new FileDto(filePath, info.Length);
                if (filesHashSet.TryGetValue(hash, out List<FileDto>? filesWithSameHashList))
                {
                    //check doubles
                    bool isDuble = false;
                    foreach (var cachedFile in filesWithSameHashList)
                    {
                        if (FileCompare(dto, cachedFile))
                        {
                            isDuble = true;
                            break;
                        }
                    }

                    if (!isDuble)
                    {
                        filesWithSameHashList.Add(dto);
                    }
                }
                else
                    filesHashSet.Add(hash, [dto]);
            }
        }

        internal static void GetClearingFilesCache(
                Dictionary<Hash, List<FileDto>> filesHashSet,
                string pathToClear,
                Action<FileDto> AddToDeleteList,
                Action<int> SetProgressBar,
                Action<string> SetStatus,
                CancellationToken ct)
        {
            int count = FileHelper.GetFilesCount(pathToClear);

            int i = 0;
            foreach (string filePath in FileHelper.GetFiles(pathToClear))
            {
                ct.ThrowIfCancellationRequested();

                //update status bar
                SetProgressBar(GetProgress(++i, count));
                SetStatus($"Processing file {i} of {count}, folder {pathToClear}");

                var info = new FileInfo(filePath);
                if (info.Length == 0)
                {
                    var emptyFileDto = new EmptyFileDto(filePath);
                    emptyFileDto.AllowDelete();
                    AddToDeleteList(emptyFileDto);
                    continue;
                }

                var hash = HashHelper.CalculateFileHash(filePath);
                var dto = new FileDto(filePath, info.Length);
                if (filesHashSet.TryGetValue(hash, out List<FileDto>? filesWithSameHashList))
                {
                    //check dubles
                    bool isDuble = false;
                    foreach (var cachedFile in filesWithSameHashList)
                    {
                        if (FileCompare(dto, cachedFile))
                        {
                            dto.AddDouble(cachedFile);
                            isDuble = true;
                            break;
                        }
                    }

                    if (isDuble)
                    {
                        dto.AllowDelete();
                        AddToDeleteList(dto);
                    }
                    else
                    {
                        filesWithSameHashList.Add(dto);
                    }

                }
                else
                    filesHashSet.Add(hash, [dto]);

            }
        }

        private static byte GetProgress(int currentCount, int totalCount)
        {
            return (byte)(currentCount * 100 / totalCount);
        }

        private static bool FileCompare(FileDto file1, FileDto file2)
        {
            // Different size -> definitely different
            if (file1.Length != file2.Length)
                return false;

            const int bufferSize = 256 * 1024 * 1024;

            using var fs1 = File.OpenRead(file1.Path);
            using var fs2 = File.OpenRead(file2.Path);

            byte[] buffer1 = new byte[bufferSize];
            byte[] buffer2 = new byte[bufferSize];

            while (true)
            {
                int read1Count = fs1.Read(buffer1, 0, buffer1.Length);
                int read2Count = fs2.Read(buffer2, 0, buffer2.Length);

                if (read1Count != read2Count)
                    return false;

                if (read1Count == 0)
                    return true;

                for (int i = 0; i < read1Count; i++)
                {
                    if (buffer1[i] != buffer2[i])
                        return false;
                }
            }
        }
    }
}
