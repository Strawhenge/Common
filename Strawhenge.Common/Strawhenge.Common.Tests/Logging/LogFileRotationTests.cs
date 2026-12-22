using System;
using System.IO;
using System.Linq;
using Strawhenge.Common.Logging.Files;
using Xunit;

namespace Strawhenge.Common.Tests.Logging.Files
{
    public class LogFileRotationTests : IDisposable
    {
        static readonly DateTime Now = new DateTime(2026, 12, 22, 14, 6, 1);

        readonly string _directory = Path.Combine(Path.GetTempPath(), "LogFileRotationTests", Guid.NewGuid().ToString());

        public void Dispose()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, recursive: true);
        }

        [Fact]
        public void Should_create_directory_and_return_timestamped_path()
        {
            var path = LogFileRotation.PrepareNewFile(_directory, maxFiles: 10, now: Now);

            Assert.True(Directory.Exists(_directory));
            Assert.Equal(Path.Combine(_directory, "log_2026-12-22_14-06-01.txt"), path);
            Assert.False(File.Exists(path));
        }

        [Fact]
        public void Should_add_suffix_when_file_for_same_second_exists()
        {
            CreateFiles("log_2026-12-22_14-06-01.txt", "log_2026-12-22_14-06-01_2.txt");

            var path = LogFileRotation.PrepareNewFile(_directory, maxFiles: 10, now: Now);

            Assert.Equal("log_2026-12-22_14-06-01_3.txt", Path.GetFileName(path));
        }

        [Fact]
        public void Should_delete_oldest_files_leaving_room_for_new_one()
        {
            CreateFiles(
                "log_2026-12-20_09-00-00.txt",
                "log_2026-12-21_09-00-00.txt",
                "log_2025-01-01_00-00-00.txt",
                "log_2026-12-22_09-00-00.txt",
                "log_2026-12-21_18-30-00.txt");

            LogFileRotation.PrepareNewFile(_directory, maxFiles: 3, now: Now);

            Assert.Equal(
                new[] { "log_2026-12-21_18-30-00.txt", "log_2026-12-22_09-00-00.txt" },
                FileNames());
        }

        [Fact]
        public void Should_delete_all_old_log_files_when_max_files_is_one()
        {
            CreateFiles("log_2026-12-21_09-00-00.txt", "log_2026-12-22_09-00-00.txt");

            LogFileRotation.PrepareNewFile(_directory, maxFiles: 1, now: Now);

            Assert.Empty(FileNames());
        }

        [Fact]
        public void Should_only_delete_files_named_like_log_files()
        {
            CreateFiles(
                "log_2026-12-21_09-00-00.txt",
                "log_notes.txt",
                "log_2026-12-21.txt",
                "Player.log",
                "logging.ini");

            LogFileRotation.PrepareNewFile(_directory, maxFiles: 1, now: Now);

            Assert.Equal(
                new[] { "logging.ini", "log_2026-12-21.txt", "log_notes.txt", "Player.log" },
                FileNames());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Should_throw_when_max_files_is_less_than_one(int maxFiles)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                LogFileRotation.PrepareNewFile(_directory, maxFiles, Now));
        }

        void CreateFiles(params string[] names)
        {
            Directory.CreateDirectory(_directory);

            foreach (var name in names)
                File.WriteAllText(Path.Combine(_directory, name), string.Empty);
        }

        string[] FileNames() =>
            Directory.GetFiles(_directory)
                .Select(Path.GetFileName)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
    }
}
