using System.Buffers;
using System.ComponentModel;
using Microsoft.Win32.SafeHandles;
using System.Diagnostics;
using System.IO.Enumeration;

namespace WinComp.helpers
{
    internal readonly record struct FileEntry(string Path, long Length);

    /// <summary>
    /// The check before deleting failed: the file is not deleted.
    /// </summary>
    internal sealed class VerificationFailedException(string message) : IOException(message);

    internal static class FileHelper
    {
        /// <summary>
        /// Extensions that are executed (not just opened) by the shell. Such files are shown in Explorer instead.
        /// </summary>
        private static readonly HashSet<string> ExecutableExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".exe", ".com", ".bat", ".cmd", ".msi", ".msp", ".scr", ".pif", ".cpl", ".lnk", ".url",
            ".ps1", ".psm1", ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh", ".hta", ".reg", ".jar",
            ".appref-ms", ".application", ".msc", ".gadget", ".inf", ".sys", ".dll"
        };

        /// <summary>
        /// Normalizes a folder path: absolute, without trailing separator.
        /// </summary>
        public static string NormalizeFolderPath(string path)
        {
            var full = Path.GetFullPath(path);
            var root = Path.GetPathRoot(full);
            if (!string.Equals(full, root, StringComparison.OrdinalIgnoreCase))
            {
                full = full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }

            return full;
        }

        /// <summary>
        /// True if <paramref name="path"/> is the same folder as <paramref name="folder"/> or lies inside it.
        /// </summary>
        public static bool IsSameOrInside(string path, string folder)
        {
            var p = NormalizeFolderPath(path);
            var f = NormalizeFolderPath(folder);

            if (string.Equals(p, f, StringComparison.OrdinalIgnoreCase))
                return true;

            if (!f.EndsWith(Path.DirectorySeparatorChar))
                f += Path.DirectorySeparatorChar;

            return p.StartsWith(f, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// True if one of folders contains the other (or they are the same).
        /// </summary>
        public static bool FoldersOverlap(string folder1, string folder2)
        {
            return IsSameOrInside(folder1, folder2) || IsSameOrInside(folder2, folder1);
        }

        /// <summary>
        /// Recursively enumerates files. Symbolic links and junctions are skipped,
        /// so the same physical file is never reached by two paths and cycles are impossible.
        /// </summary>
        public static IEnumerable<string> GetFiles(string folderPath, Action<string>? onError = null)
        {
            return EnumerateFiles(folderPath, onError).Select(x => x.Path);
        }

        /// <summary>
        /// Same as <see cref="GetFiles"/>, but also returns file sizes. Sizes and attributes are taken from
        /// the directory listing, so no additional system call is made per file.
        /// </summary>
        public static IEnumerable<FileEntry> EnumerateFiles(string folderPath, Action<string>? onError = null)
        {
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = false,
                IgnoreInaccessible = false,
                ReturnSpecialDirectories = false,
                AttributesToSkip = FileAttributes.ReparsePoint, // links and junctions; hidden and system files are included
            };

            var pending = new Stack<string>();
            pending.Push(folderPath);

            var entries = new List<(string Path, long Length, bool IsDirectory)>();
            while (pending.Count > 0)
            {
                string path = pending.Pop();

                entries.Clear();
                try
                {
                    var enumerable = new FileSystemEnumerable<(string, long, bool)>(
                        path,
                        (ref FileSystemEntry e) => (e.ToFullPath(), e.Length, e.IsDirectory),
                        options);
                    entries.AddRange(enumerable);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    onError?.Invoke($"{path}: {ex.Message}");
                }

                foreach (var entry in entries)
                {
                    if (entry.IsDirectory)
                        pending.Push(entry.Path);
                    else
                        yield return new FileEntry(entry.Path, entry.Length);
                }
            }
        }

        /// <summary>
        /// Compares the content of two files byte by byte. Exceptions on opening or reading are thrown.
        /// </summary>
        public static bool ContentEquals(string path1, string path2, CancellationToken ct = default)
        {
            const int bufferSize = 1024 * 1024;

            // FileShare.Read: nobody can change the files while they are compared
            using var h1 = File.OpenHandle(path1, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.SequentialScan);
            using var h2 = File.OpenHandle(path2, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.SequentialScan);

            long length = RandomAccess.GetLength(h1);
            if (length != RandomAccess.GetLength(h2))
                return false;

            byte[] buffer1 = ArrayPool<byte>.Shared.Rent(bufferSize);
            byte[] buffer2 = ArrayPool<byte>.Shared.Rent(bufferSize);
            try
            {
                long offset = 0;
                while (offset < length)
                {
                    ct.ThrowIfCancellationRequested();

                    int count = (int)Math.Min(bufferSize, length - offset);
                    var span1 = buffer1.AsSpan(0, count);
                    var span2 = buffer2.AsSpan(0, count);
                    if (ReadExactly(h1, span1, offset) != count || ReadExactly(h2, span2, offset) != count)
                        return false; // file was truncated meanwhile

                    if (!span1.SequenceEqual(span2))
                        return false;

                    offset += count;
                }

                return true;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer1);
                ArrayPool<byte>.Shared.Return(buffer2);
            }
        }

        private static int ReadExactly(SafeFileHandle handle, Span<byte> buffer, long offset)
        {
            int total = 0;
            while (total < buffer.Length)
            {
                int read = RandomAccess.Read(handle, buffer[total..], offset + total);
                if (read == 0)
                    break;
                total += read;
            }

            return total;
        }

        /// <summary>
        /// Opens a file with its associated program. Executable files are not run: they are shown in Explorer.
        /// </summary>
        public static void OpenFile(string filePath)
        {
            if (ExecutableExtensions.Contains(Path.GetExtension(filePath)))
            {
                ShowInExplorer(filePath);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Win32Exception)
            {
                // no associated program
                ShowInExplorer(filePath);
            }
        }

        public static void ShowInExplorer(string filePath)
        {
            var psi = new ProcessStartInfo("explorer.exe") { UseShellExecute = false };
            psi.ArgumentList.Add($"/select,{filePath}");
            Process.Start(psi);
        }
    }
}
