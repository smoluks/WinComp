namespace WinComp.dto
{
    /// <summary>
    /// Info about file fith zero size
    /// </summary>
    internal class EmptyFileDto : FileDto
    {

        internal EmptyFileDto(string file) : base(file, 0)
        {
        }

        public override string ToString()
        {
            return _path + " (zero size)";
        }
    }
}
