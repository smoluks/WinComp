using WinComp.helpers;

namespace WinComp.dto
{
    /// <summary>
    /// Info about file with zero size
    /// </summary>
    internal class EmptyFileDto : FileDto
    {

        internal EmptyFileDto(string file) : base(file, 0)
        {
        }

        protected override void VerifyBeforeDelete(CancellationToken ct)
        {
            if (new FileInfo(_path).Length != 0)
                throw new VerificationFailedException("the file is not empty anymore");
        }

        public override string ToString()
        {
            return _path + " (zero size)";
        }
    }
}
