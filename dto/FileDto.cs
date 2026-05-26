using System.Collections.ObjectModel;

namespace WinComp.dto
{
    /// <summary>
    /// Info about one file
    /// </summary>
    internal class FileDto
    {
        protected readonly string _path;
        private readonly long _length;
        private bool _readOnly = true;
        private bool _isDeleted = false;
        private readonly List<FileDto> _doubles = new List<FileDto>();

        internal FileDto(string file, long length)
        {
            _path = file;
            _length = length;
        }

        internal string Path { get { return _path; } }

        internal long Length { get { return _length; } }


        internal ReadOnlyCollection<FileDto> Duples { get { return _doubles.AsReadOnly(); } }

        internal void AddDouble(FileDto cachedFile)
        {
            _doubles.Add(cachedFile);
        }

        internal void AllowDelete()
        {
            _readOnly = false;
        }

        internal void DeleteFromPC()
        {
            if (_readOnly)
            {
                throw new InvalidOperationException("Not marked for delete");
            }

            if (_isDeleted) {
                throw new InvalidOperationException("Already deleted");
            }

            if (File.Exists(_path))
            {
                File.Delete(_path);
            }

            _isDeleted = true;
        }

        public override string ToString()
        {
            var result = _path;
            if(_doubles.Count > 0)
            {
                result += $" (copy of {string.Join(", ", _doubles.Select(x => x.Path))})";
            }

            return result;
        }
    }
}
