using Blake3;
using System.Buffers;
using Microsoft.Win32.SafeHandles;

namespace WinComp.helpers
{
    internal static class HashHelper
    {
        private const int BufferSize = 1024 * 1024;

        /// <summary>
        /// Size of the head and of the tail of a file used for the quick hash.
        /// Files not bigger than 2 * PartSize are hashed completely by <see cref="CalculatePartialHash"/>.
        /// </summary>
        internal const int PartSize = 64 * 1024;

        /// <summary>
        /// Hash of the whole file content.
        /// </summary>
        internal static Hash CalculateFileHash(string filePath, CancellationToken ct = default)
        {
            using var handle = OpenRead(filePath);
            long length = RandomAccess.GetLength(handle);
            using var hasher = Hasher.New();

            byte[] buffer = ArrayPool<byte>.Shared.Rent((int)Math.Min(BufferSize, Math.Max(length, 1)));
            try
            {
                long offset = 0;
                int read;
                while ((read = RandomAccess.Read(handle, buffer, offset)) > 0)
                {
                    ct.ThrowIfCancellationRequested();
                    hasher.Update(buffer.AsSpan(0, read));
                    offset += read;
                }

                if (offset != length)
                    throw new IOException("The file was changed while reading");
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }

            return hasher.Finalize();
        }

        /// <summary>
        /// Quick hash: the head and the tail of the file plus its length.
        /// <paramref name="isComplete"/> is true when the whole file was read, then the result can be used as the full hash.
        /// </summary>
        internal static Hash CalculatePartialHash(string filePath, out bool isComplete)
        {
            using var handle = OpenRead(filePath);
            long length = RandomAccess.GetLength(handle);
            using var hasher = Hasher.New();

            isComplete = length <= 2L * PartSize;
            if (isComplete)
            {
                // small file: the "partial" hash is the full hash, so it is calculated the same way
                byte[] buffer = ArrayPool<byte>.Shared.Rent((int)Math.Max(length, 1));
                try
                {
                    int total = ReadExactly(handle, buffer.AsSpan(0, (int)length), 0);
                    if (total != length)
                        throw new IOException("The file was changed while reading");
                    hasher.Update(buffer.AsSpan(0, total));
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(buffer);
                }

                return hasher.Finalize();
            }

            byte[] part = ArrayPool<byte>.Shared.Rent(PartSize);
            try
            {
                if (ReadExactly(handle, part.AsSpan(0, PartSize), 0) != PartSize)
                    throw new IOException("The file was changed while reading");
                hasher.Update(part.AsSpan(0, PartSize));

                if (ReadExactly(handle, part.AsSpan(0, PartSize), length - PartSize) != PartSize)
                    throw new IOException("The file was changed while reading");
                hasher.Update(part.AsSpan(0, PartSize));
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(part);
            }

            hasher.Update(BitConverter.GetBytes(length));
            return hasher.Finalize();
        }

        private static SafeFileHandle OpenRead(string filePath)
        {
            return File.OpenHandle(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.SequentialScan);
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
    }
}
