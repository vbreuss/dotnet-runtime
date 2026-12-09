// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Xunit;

namespace System.IO.Tests
{
    public class File_Replace_str_str_str : FileSystemTest
    {
        #region Utilities

        protected virtual void Replace(string source, string dest, string destBackup)
        {
            File.Replace(source, dest, destBackup);
        }

        protected virtual void Replace(string source, string dest, string destBackup, bool ignoreMetadataErrors)
        {
            File.Replace(source, dest, destBackup, ignoreMetadataErrors);
        }

        #endregion

        #region UniversalTests

        [Fact]
        public void NullFileName()
        {
            AssertExtensions.Throws<ArgumentNullException>("sourceFileName", () => File.Replace(null, "", ""));
            AssertExtensions.Throws<ArgumentNullException>("destinationFileName", () => File.Replace("", null, ""));
        }

        [Fact]
        public void NoBackup_FileCopiedAndDeleted()
        {
            string srcPath = GetTestFilePath();
            string destPath = GetTestFilePath();

            byte[] srcContents = new byte[] { 1, 2, 3, 4, 5 };
            File.WriteAllBytes(srcPath, srcContents);

            byte[] destContents = new byte[] { 6, 7, 8, 9, 10 };
            File.WriteAllBytes(destPath, destContents);

            Replace(srcPath, destPath, null);

            Assert.False(File.Exists(srcPath));
            Assert.Equal(srcContents, File.ReadAllBytes(destPath));
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public void Backup_FileCopiedAndDeleted_DestCopied(bool backupExists, bool ignoreMetadataErrors)
        {
            string srcPath = GetTestFilePath();
            string destPath = GetTestFilePath();
            string destBackupPath = GetTestFilePath();

            byte[] srcContents = new byte[] { 1, 2, 3, 4, 5 };
            File.WriteAllBytes(srcPath, srcContents);

            byte[] destContents = new byte[] { 6, 7, 8, 9, 10 };
            File.WriteAllBytes(destPath, destContents);

            if (backupExists)
            {
                File.Create(destBackupPath).Dispose();
            }

            Replace(srcPath, destPath, destBackupPath, ignoreMetadataErrors);

            Assert.False(File.Exists(srcPath));
            Assert.Equal(srcContents, File.ReadAllBytes(destPath));
            Assert.Equal(destContents, File.ReadAllBytes(destBackupPath));
        }

        [Fact]
        public void NonExistentSourcePath_ThrowsException()
        {
            string src = GetTestFilePath();
            string dest = GetTestFilePath();
            File.Create(dest).Dispose();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, dest, null));
            Assert.Equal(src, ex.FileName);
        }

        [Fact]
        public void NonExistentDestPath_ThrowsException()
        {
            string src = GetTestFilePath();
            string dest = GetTestFilePath();
            File.Create(src).Dispose();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, dest, null));
            Assert.Equal(dest, ex.FileName);
        }

        [Fact]
        public void NonExistentDestPathWithBackup_ThrowsFileNotFoundException()
        {
            string src = GetTestFilePath();
            string dest = GetTestFilePath();
            string backup = GetTestFilePath();
            File.Create(src).Dispose();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, dest, backup));
            Assert.Equal(dest, ex.FileName);
        }

        [Fact]
        public void NonExistentSourcePathWithTrailingSeparator_ThrowsFileNotFoundException()
        {
            string src = GetTestFilePath() + Path.DirectorySeparatorChar;
            string dest = GetTestFilePath();
            File.Create(dest).Dispose();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, dest, null));
            Assert.Equal(src, ex.FileName);
        }

        [Fact]
        public void NonExistentDestPathWithTrailingSeparator_ThrowsFileNotFoundException()
        {
            string src = GetTestFilePath();
            string dest = GetTestFilePath() + Path.DirectorySeparatorChar;
            File.Create(src).Dispose();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, dest, null));
            Assert.Equal(dest, ex.FileName);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void NonExistentSourceDirectory_ThrowsDirectoryNotFoundException(bool ignoreMetadataErrors)
        {
            string src = Path.Combine(GetTestFilePath(), "source");
            string dest = GetTestFilePath();
            File.Create(dest).Dispose();

            DirectoryNotFoundException ex = Assert.Throws<DirectoryNotFoundException>(() => Replace(src, dest, null, ignoreMetadataErrors));
            Assert.Equal(src, ex.DirectoryPath);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void NonExistentDestDirectory_ThrowsDirectoryNotFoundException(bool ignoreMetadataErrors)
        {
            string src = GetTestFilePath();
            string dest = Path.Combine(GetTestFilePath(), "dest");
            File.Create(src).Dispose();

            DirectoryNotFoundException ex = Assert.Throws<DirectoryNotFoundException>(() => Replace(src, dest, null, ignoreMetadataErrors));
            Assert.Equal(dest, ex.DirectoryPath);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void NonExistentBackupDirectory_ThrowsDirectoryNotFoundException(bool ignoreMetadataErrors)
        {
            string src = GetTestFilePath();
            string dest = GetTestFilePath();
            string backup = Path.Combine(GetTestFilePath(), "backup");
            File.Create(src).Dispose();
            File.Create(dest).Dispose();

            DirectoryNotFoundException ex = Assert.Throws<DirectoryNotFoundException>(() => Replace(src, dest, backup, ignoreMetadataErrors));
            Assert.Equal(backup, ex.DirectoryPath);
        }

        [Fact]
        public void NonExistentSourceFileAndDestDirectory_ReportsSource()
        {
            string src = GetTestFilePath();

            FileNotFoundException ex = Assert.Throws<FileNotFoundException>(() => Replace(src, Path.Combine(GetTestFilePath(), "dest"), null));
            Assert.Equal(src, ex.FileName);
        }

        [Fact]
        public void NonExistentDestFileAndBackupDirectory_ReportsBackup()
        {
            string src = GetTestFilePath();
            string backup = Path.Combine(GetTestFilePath(), "backup");
            File.Create(src).Dispose();

            DirectoryNotFoundException ex = Assert.Throws<DirectoryNotFoundException>(() => Replace(src, GetTestFilePath(), backup));
            Assert.Equal(backup, ex.DirectoryPath);
        }

        [Fact]
        public void InvalidFileNames()
        {
            string testFile = GetTestFilePath();
            string testFile2 = GetTestFilePath();
            File.Create(testFile).Dispose();

            Assert.Throws<ArgumentException>(() => Replace(testFile, "\0", null));
            Assert.Throws<ArgumentException>(() => Replace(testFile, "*\0*", null));

            Assert.Throws<ArgumentException>(() => Replace("*\0*", testFile, null));
            Assert.Throws<ArgumentException>(() => Replace("\0", testFile, null));

            Assert.Throws<ArgumentException>(() => Replace(testFile, testFile2, "\0"));
            Assert.Throws<ArgumentException>(() => Replace(testFile, testFile2, "*\0*"));
        }

        [Fact]
        public void SourceCannotBeADirectory()
        {
            string testFile = GetTestFilePath();
            File.Create(testFile).Dispose();
            string testDir = GetTestFilePath();
            Directory.CreateDirectory(testDir);

            Assert.Throws<UnauthorizedAccessException>(() => File.Replace(testDir, testFile, null));
        }

        [Fact]
        public void DestinationCannotBeADirectory()
        {
            string testFile = GetTestFilePath();
            File.Create(testFile).Dispose();
            string testDir = GetTestFilePath();
            Directory.CreateDirectory(testDir);

            Assert.Throws<UnauthorizedAccessException>(() => File.Replace(testFile, testDir, null));
        }

        [Fact]
        public void SourceAndDestinationCannotBeTheSame()
        {
            string testFile = GetTestFilePath();
            File.Create(testFile).Dispose();

            Assert.Throws<IOException>(() => File.Replace(testFile, testFile, null));
        }

        #endregion
    }

    public class File_Replace_str_str_str_b : File_Replace_str_str_str
    {
        #region Utilities

        protected override void Replace(string source, string dest, string destBackup)
        {
            File.Replace(source, dest, destBackup, false);
        }

        #endregion
    }
}
