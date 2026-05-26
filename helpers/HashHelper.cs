using Blake3;

namespace WinComp.helpers
{
    internal class HashHelper
    {
        internal static Hash CalculateFileHash(string filePath)
        {
            using (var fileStream = File.OpenRead(filePath))
            using (var blake3Stream = new Blake3Stream(fileStream))
            {
                // Reading through the stream computes the hash
                byte[] buffer = new byte[8192];
                while (blake3Stream.Read(buffer, 0, buffer.Length) > 0) { }

                // Finalize the hash after reading
                var hash = blake3Stream.ComputeHash();
                return hash;
            }
        }
    }
}
