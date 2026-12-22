using System;
using System.IO;
using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Logging;
using UnityEditor;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class LogFileTemplateTests
    {
        string _directory;

        [SetUp]
        public void SetUp()
        {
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
            LogFileTemplate.WriteIfMissing(_directory);

            var text = File.ReadAllText(Path.Combine(_directory, LoggingSetup.ConfigFileName));
            StringAssert.Contains("Enabled = false", text);
            StringAssert.Contains($"# {GlobalUnityLogger.Category} = All", text);
        }

        [Test]
        public void Should_leave_out_excluded_categories()
        {
            LogFileTemplate.WriteIfMissing(_directory, GlobalUnityLogger.Category);

            var text = File.ReadAllText(Path.Combine(_directory, LoggingSetup.ConfigFileName));
            StringAssert.DoesNotContain($"# {GlobalUnityLogger.Category} = All", text);
        }

        [Test]
        public void Should_not_overwrite_existing_file()
        {
            var path = Path.Combine(_directory, LoggingSetup.ConfigFileName);
            File.WriteAllText(path, "Enabled = true");

            LogFileTemplate.WriteIfMissing(_directory);

            Assert.AreEqual("Enabled = true", File.ReadAllText(path));
        }

        static string Normalize(string path) => path.Replace('\\', '/');
    }
}
