using Blake3;
using System.Collections.ObjectModel;
using WinComp.helpers;

namespace WinComp.dto
{
    /// <summary>
    /// Info about one file
    /// </summary>
    public class FileDto
    {
        protected readonly string _path;
        private readonly long _length;
        private bool _readOnly = true;
        private bool _isDeleted = false;
        private readonly List<FileDto> _duplicates = new List<FileDto>();

        internal FileDto(string file, long length)
        {
            _path = System.IO.Path.GetFullPath(file);
            _length = length;
        }

        internal string Path { get { return _path; } }

        internal long Length { get { return _length; } }

        internal bool IsDeleted { get { return _isDeleted; } }

        internal ReadOnlyCollection<FileDto> Duplicates { get { return _duplicates.AsReadOnly(); } }

        /// <summary>
        /// True for files from reference folders: they are never deleted.
        /// </summary>
        internal bool IsReference { get; init; }

        /// <summary>
        /// Position in the enumeration order: the first file of a group of equal files is kept as the original.
        /// </summary>
        internal int Order { get; init; }

        /// <summary>
        /// Hash of the head and the tail of the file (see <see cref="HashHelper.CalculatePartialHash"/>).
        /// </summary>
        internal Hash? QuickHash { get; set; }

        /// <summary>
        /// Hash of the whole content.
        /// </summary>
        internal Hash? FullHash { get; set; }

        internal void AddDuplicate(FileDto cachedFile)
        {
            if (string.Equals(cachedFile.Path, _path, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("File can't be a duplicate of itself");
            }

            _duplicates.Add(cachedFile);
        }

        internal void AllowDelete()
        {
            _readOnly = false;
        }

        /// <summary>
        /// Checks right before deleting that the file is still a copy of its original.
        /// Throws <see cref="VerificationFailedException"/> if not.
        /// </summary>
        protected virtual void VerifyBeforeDelete(CancellationToken ct)
        {
            if (_duplicates.Count == 0)
                throw new VerificationFailedException("there is no original to compare with");

            var original = _duplicates[0];
            if (!File.Exists(original.Path))
                throw new VerificationFailedException($"the original {original.Path} doesn't exist anymore");

            if (!FileHelper.ContentEquals(_path, original.Path, ct))
                throw new VerificationFailedException($"the content differs from the original {original.Path}");
        }

        /// <summary>
        /// Deletes the file after checking that it is still equal to its original.
        /// </summary>
        internal void DeleteFromPC(bool toRecycleBin = false, CancellationToken ct = default)
        {
            if (_readOnly)
            {
                throw new InvalidOperationException("Not marked for delete");
            }

            if (_isDeleted)
            {
                return;
            }

            if (File.Exists(_path))
            {
                VerifyBeforeDelete(ct);

                var attributes = File.GetAttributes(_path);
                if (attributes.HasFlag(FileAttributes.ReadOnly))
                {
                    File.SetAttributes(_path, attributes & ~FileAttributes.ReadOnly);
                }

                if (toRecycleBin)
                {
                    Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                        _path,
                        Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs,
                        Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin,
                        Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException);
                }
                else
                {
                    File.Delete(_path);
                }
            }

            _isDeleted = true;
        }

        public override string ToString()
        {
            var result = _path;
            if (_duplicates.Count > 0)
            {
                result += $" (copy of {string.Join(", ", _duplicates.Select(x => x.Path))})";
            }

            return result;
        }
    }
}
