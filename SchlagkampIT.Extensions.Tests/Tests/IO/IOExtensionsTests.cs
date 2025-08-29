using Xunit;
using SchlagkampIT.Extensions;
using System;
using System.IO;
using System.Linq;
using System.Globalization;

namespace SchlagkampIT.Extensions.Tests.IO
{
    public class IOExtensionsTests : IDisposable
    {
        private readonly string tmpDir;
        private readonly string tmpFile;
        public IOExtensionsTests()
        {
            tmpDir = Path.Combine(Path.GetTempPath(), "SchlagkampIT.Tests", Guid.NewGuid().ToString());
            tmpFile = Path.Combine(tmpDir, "test.txt");
        }
    [Fact]
        public void EnsureDirectoryAndDelete_Works()
        {
            Assert.True(tmpDir.EnsureDirectory());
            Assert.True(Directory.Exists(tmpDir));
            File.WriteAllText(tmpFile, "x");
            Assert.True(File.Exists(tmpFile));
            Assert.True(tmpFile.EnsureDeletedFile());
            Assert.False(File.Exists(tmpFile));
            Assert.True(tmpDir.EnsureDeletedDirectory());
            Assert.False(Directory.Exists(tmpDir));
        }
    [Fact]
        public void EnumerateFilesWithExtensions_Works()
        {
            tmpDir.EnsureDirectory();
            File.WriteAllText(tmpFile, "x");
            var files = IOExtensions.EnumerateFilesWithExtensions(tmpDir, new[] {"*"}, SearchOption.TopDirectoryOnly).ToList();
            Assert.Contains(tmpFile, files);
            tmpDir.EnsureDeletedDirectory();
        }
    [Fact]
        public void FormatSize_Works()
        {
            var expectedKb = string.Format(CultureInfo.CurrentCulture, "{0:0.00} KB", 1024d / 1024d);
            var expectedB = string.Format(CultureInfo.CurrentCulture, "{0:0.00} B", 512d);
            Assert.Equal(expectedKb, IOExtensions.FormatSize(1024));
            Assert.Equal(expectedB, IOExtensions.FormatSize(512));
        }
        
    public void Dispose()
        {
            try { if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true); } catch {}
        }
    }
}
