using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Logging;
using Strawhenge.Common.Unity.Logging;
using UnityEditor;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    public class LogFileTemplateTests
    {
        string _directory;
        TestOutputLogger _logger;

        [SetUp]
        public void SetUp()
        {
            _logger = new TestOutputLogger();

            _directory = Path.Combine(Path.GetTempPath(), "LogFileTemplateTests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_directory, recursive: true);
        }

        [TestCase(BuildTarget.StandaloneWindows64, "C:/Builds/Game/Game.exe", "C:/Builds/Game")]
        [TestCase(BuildTarget.StandaloneWindows, "C:/Builds/Game/Game.exe", "C:/Builds/Game")]
        [TestCase(BuildTarget.StandaloneLinux64, "/builds/game/Game.x86_64", "/builds/game")]
        [TestCase(BuildTarget.StandaloneOSX, "/Builds/Game.app", "/Builds/Game.app")]
        public void Should_use_folder_that_logging_setup_reads(BuildTarget platform, string outputPath, string expected)
        {
            Assert.IsTrue(LogFileTemplate.TryGetGameDirectory(platform, outputPath, out var gameDirectory));
            Assert.AreEqual(Normalize(expected), Normalize(gameDirectory));
        }

        [TestCase(BuildTarget.Android)]
        [TestCase(BuildTarget.iOS)]
        [TestCase(BuildTarget.WebGL)]
        public void Should_skip_other_platforms(BuildTarget platform)
        {
            Assert.IsFalse(LogFileTemplate.TryGetGameDirectory(platform, "/Builds/Game", out _));
        }

        [Test]
        public void Should_write_template_with_logging_off()
        {
            WriteIfMissing();

            var text = File.ReadAllText(Path.Combine(_directory, LoggingSetup.ConfigFileName));
            StringAssert.Contains("Enabled = false", text);
            StringAssert.StartsWith("[Information] Wrote logging.ini template", _logger.Messages.Single());
        }

        [Test]
        public void Should_include_global_under_levels_when_global_is_excluded()
        {
            WriteIfMissing("Global", "Uncategorized");

            var text = File.ReadAllText(Path.Combine(_directory, LoggingSetup.ConfigFileName));
            var levelsStart = text.IndexOf("\n[Levels]", StringComparison.Ordinal);
            var categoriesStart = text.IndexOf("\n[Categories]", StringComparison.Ordinal);
            var levels = text.Substring(levelsStart, categoriesStart - levelsStart);
            StringAssert.Contains("# Global = Warning, Error", levels);
            StringAssert.Contains("# Uncategorized = Warning, Error", levels);
        }

        [Test]
        public void Should_not_overwrite_existing_file()
        {
            var path = Path.Combine(_directory, LoggingSetup.ConfigFileName);
            File.WriteAllText(path, "Enabled = true");

            WriteIfMissing();

            Assert.AreEqual("Enabled = true", File.ReadAllText(path));
            StringAssert.Contains("already exists", _logger.Messages.Single());
        }

        [Test]
        public void Should_warn_when_directory_does_not_exist()
        {
            var directory = Path.Combine(_directory, "Missing");

            LogFileTemplate.WriteIfMissing(directory, Array.Empty<string>(), _logger);

            Assert.IsFalse(Directory.Exists(directory));
            StringAssert.StartsWith("[Warning]", _logger.Messages.Single());
        }

        void WriteIfMissing(params string[] excludedCategories) =>
            LogFileTemplate.WriteIfMissing(_directory, excludedCategories, _logger);

        static string Normalize(string path) => path.Replace('\\', '/');
    }
}
