using WinComp.dto;
using WinComp.helpers;
using WinComp.logic;

namespace TestProject
{
    public sealed class LogicTests : IDisposable
    {
        private readonly string _root;
        private readonly string _reference;
        private readonly string _clearing;

        public LogicTests()
        {
            _root = Path.Combine(Path.GetTempPath(), "WinCompTests_" + Guid.NewGuid().ToString("N"));
            _reference = Path.Combine(_root, "reference");
            _clearing = Path.Combine(_root, "clearing");
            Directory.CreateDirectory(_reference);
            Directory.CreateDirectory(_clearing);
        }

        public void Dispose()
        {
            try
            {
                foreach (var file in Directory.GetFiles(_root, "*", SearchOption.AllDirectories))
                    File.SetAttributes(file, FileAttributes.Normal);
                Directory.Delete(_root, true);
            }
            catch (IOException) { }
        }

        private static string Write(string folder, string name, string content)
        {
            var path = Path.Combine(folder, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
            return path;
        }

        private List<FileDto> Scan(string clearing, params string[] references)
        {
            var found = new List<FileDto>();
            Logic.ProcessAsync(clearing, references, found.Add, null, null, CancellationToken.None).GetAwaiter().GetResult();
            return found;
        }

        [Fact]
        public void FindsCopyOfReferenceFile()
        {
            var original = Write(_reference, "a.txt", "hello world");
            var copy = Write(_clearing, "sub/a_copy.txt", "hello world");
            Write(_clearing, "other.txt", "hello WORLD"); // same size, other content

            var found = Scan(_clearing, _reference);

            var dto = Assert.Single(found);
            Assert.Equal(Path.GetFullPath(copy), dto.Path);
            Assert.Equal(Path.GetFullPath(original), Assert.Single(dto.Duplicates).Path);
        }

        [Fact]
        public void FindsDuplicatesInsideClearingFolder()
        {
            Write(_clearing, "1.txt", "same");
            Write(_clearing, "2.txt", "same");

            var found = Scan(_clearing);

            Assert.Single(found);
        }

        [Fact]
        public void EmptyFilesAreMarkedForDelete()
        {
            Write(_clearing, "empty.txt", "");

            var found = Scan(_clearing, _reference);

            Assert.IsType<EmptyFileDto>(Assert.Single(found));
        }

        [Fact]
        public void OverlappingFoldersAreRejected()
        {
            Write(_clearing, "a.txt", "data");

            Assert.Throws<ArgumentException>(() => Scan(_clearing, _root));
            Assert.Throws<ArgumentException>(() => Scan(_root, _clearing));
            Assert.Throws<ArgumentException>(() => Scan(_clearing, _clearing + Path.DirectorySeparatorChar));
            Assert.True(File.Exists(Path.Combine(_clearing, "a.txt")));
        }

        [Fact]
        public void NestedReferenceFoldersDoNotProduceSelfDuplicates()
        {
            Write(_reference, "inner/a.txt", "data");
            Write(_clearing, "a.txt", "data");

            var found = Scan(_clearing, _reference, Path.Combine(_reference, "inner"));

            Assert.Single(found);
        }

        [Fact]
        public void CancellationStopsScan()
        {
            Write(_clearing, "a.txt", "data");
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Assert.ThrowsAny<OperationCanceledException>(
                () => Logic.ProcessAsync(_clearing, [], _ => { }, null, null, cts.Token).GetAwaiter().GetResult());
        }

        private static FileDto CopyOf(string path, string originalPath)
        {
            var dto = new FileDto(path, new FileInfo(path).Length);
            dto.AddDuplicate(new FileDto(originalPath, new FileInfo(originalPath).Length));
            dto.AllowDelete();
            return dto;
        }

        [Fact]
        public void DeleteRemovesReadOnlyFileAndCanBeRepeated()
        {
            var original = Write(_reference, "orig.txt", "x");
            var path = Write(_clearing, "ro.txt", "x");
            File.SetAttributes(path, FileAttributes.ReadOnly);
            var dto = CopyOf(path, original);

            dto.DeleteFromPC();
            dto.DeleteFromPC();

            Assert.False(File.Exists(path));
            Assert.True(File.Exists(original));
        }

        [Fact]
        public void DeleteIsRefusedWhenContentChanged()
        {
            var original = Write(_reference, "orig.txt", "same data");
            var path = Write(_clearing, "copy.txt", "same data");
            var dto = CopyOf(path, original);

            File.WriteAllText(path, "same dat4"); // changed after the scan, size is the same

            Assert.Throws<VerificationFailedException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
            Assert.False(dto.IsDeleted);
        }

        [Fact]
        public void DeleteIsRefusedWhenOriginalChanged()
        {
            var original = Write(_reference, "orig.txt", "same data");
            var path = Write(_clearing, "copy.txt", "same data");
            var dto = CopyOf(path, original);

            File.WriteAllText(original, "other data");

            Assert.Throws<VerificationFailedException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
        }

        [Fact]
        public void DeleteIsRefusedWhenOriginalIsGone()
        {
            var original = Write(_reference, "orig.txt", "data");
            var path = Write(_clearing, "copy.txt", "data");
            var dto = CopyOf(path, original);

            File.Delete(original);

            Assert.Throws<VerificationFailedException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
        }

        [Fact]
        public void DeleteIsRefusedWithoutOriginal()
        {
            var path = Write(_clearing, "file.txt", "data");
            var dto = new FileDto(path, 4);
            dto.AllowDelete();

            Assert.Throws<VerificationFailedException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
        }

        [Fact]
        public void EmptyFileIsNotDeletedWhenItGotContent()
        {
            var path = Write(_clearing, "empty.txt", "");
            var dto = new EmptyFileDto(path);
            dto.AllowDelete();

            File.WriteAllText(path, "now it has data");

            Assert.Throws<VerificationFailedException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
        }

        [Fact]
        public void FoundDuplicatesCanBeDeleted()
        {
            var original = Write(_reference, "a.bin", new string('x', 500_000));
            var copy = Write(_clearing, "a.bin", new string('x', 500_000));

            var dto = Assert.Single(Scan(_clearing, _reference));
            dto.DeleteFromPC();

            Assert.False(File.Exists(copy));
            Assert.True(File.Exists(original));
        }

        [Fact]
        public void DeleteWithoutPermissionThrows()
        {
            var path = Write(_clearing, "keep.txt", "x");
            var dto = new FileDto(path, 1);

            Assert.Throws<InvalidOperationException>(() => dto.DeleteFromPC());
            Assert.True(File.Exists(path));
        }

        [Theory]
        [InlineData(100)]                     // small file: hashed completely at once
        [InlineData(3 * 1024 * 1024 + 17)]    // big file: quick hash of head and tail, then the full hash
        public void SameSizeDifferentContentIsNotDuplicate(int size)
        {
            var data = new byte[size];
            new Random(1).NextBytes(data);
            File.WriteAllBytes(Path.Combine(_reference, "orig.bin"), data);
            File.WriteAllBytes(Path.Combine(_clearing, "copy.bin"), data);

            var middle = (byte[])data.Clone();
            middle[size / 2] ^= 0xFF; // head and tail are equal - only the full hash sees the difference
            File.WriteAllBytes(Path.Combine(_clearing, "middle.bin"), middle);

            var last = (byte[])data.Clone();
            last[^1] ^= 0xFF;
            File.WriteAllBytes(Path.Combine(_clearing, "last.bin"), last);

            var found = Scan(_clearing, _reference);

            var dto = Assert.Single(found);
            Assert.EndsWith("copy.bin", dto.Path);
        }

        [Fact]
        public void ResultDoesNotDependOnParallelism()
        {
            var rnd = new Random(2);
            for (int i = 0; i < 50; i++)
            {
                var data = new byte[rnd.Next(1, 300_000)];
                rnd.NextBytes(data);
                File.WriteAllBytes(Path.Combine(_reference, $"r{i}.bin"), data);
                if (i % 2 == 0)
                    File.WriteAllBytes(Path.Combine(_clearing, $"c{i}.bin"), data);
            }

            var old = Logic.MaxParallelism;
            try
            {
                Logic.MaxParallelism = 1;
                var single = Scan(_clearing, _reference).Select(x => x.Path).ToList();
                Logic.MaxParallelism = 8;
                var parallel = Scan(_clearing, _reference).Select(x => x.Path).ToList();

                Assert.Equal(25, single.Count);
                Assert.Equal(single, parallel);
            }
            finally
            {
                Logic.MaxParallelism = old;
            }
        }

        [Fact]
        public void HiddenFilesAreScanned()
        {
            Write(_reference, "a.txt", "data");
            var hidden = Write(_clearing, "h.txt", "data");
            File.SetAttributes(hidden, FileAttributes.Hidden);

            Assert.Single(Scan(_clearing, _reference));
        }

        [Theory]
        [InlineData(0, 0, 100)]
        [InlineData(5, 10, 50)]
        [InlineData(15, 10, 100)]
        public void ProgressIsClamped(int current, int total, int expected)
        {
            Assert.Equal(expected, Logic.GetProgress(current, total));
        }

        [Theory]
        [InlineData(@"C:\a\b", @"C:\a", true)]
        [InlineData(@"C:\a", @"C:\a\", true)]
        [InlineData(@"C:\ab", @"C:\a", false)]
        [InlineData(@"c:\A\b", @"C:\a", true)]
        [InlineData(@"D:\a", @"C:\", false)]
        [InlineData(@"C:\a", @"C:\", true)]
        public void IsSameOrInside(string path, string folder, bool expected)
        {
            Assert.Equal(expected, FileHelper.IsSameOrInside(path, folder));
        }
    }
}
