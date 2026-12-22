using System;
using System.Linq;
using FunctionalUtilities;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using Xunit;

namespace Strawhenge.Common.Tests.Logging.Files
{
    public class LogFileSettingsTemplateTests
    {
        [Fact]
        public void Should_parse_without_problems_with_logging_off_and_no_overrides()
        {
            var template = LogFileSettingsTemplate.Create(new[] { "Player", "Global" });

            var result = LogFileSettingsParser.Parse(template);

            Assert.Empty(result.Problems);
            Assert.False(result.Settings.Enabled);
            Assert.False(result.Settings.Directory.HasSome());
            Assert.Equal(LogFileSettings.DefaultMaxFiles, result.Settings.MaxFiles);
            Assert.Null(result.Settings.DefaultLogLevel);
            Assert.Null(result.Settings.GlobalLogLevel);
            Assert.Null(result.Settings.UncategorizedLogLevel);
            Assert.Empty(result.Settings.CategoryLogLevels);
        }

        [Fact]
        public void Should_list_categories_commented_out_sorted_and_without_duplicates()
        {
            var template = LogFileSettingsTemplate.Create(new[] { "Player", "Global", "inventory", "player", " ", null });

            var categoryLines = Lines(template)
                .SkipWhile(line => line != "[Categories]")
                .Skip(1)
                .ToArray();

            Assert.Equal(new[] { "# Global = All", "# inventory = All", "# Player = All" }, categoryLines);
        }

        [Fact]
        public void Should_apply_category_when_its_line_is_uncommented()
        {
            var template = LogFileSettingsTemplate.Create(new[] { "Player" })
                .Replace("Enabled = false", "Enabled = true")
                .Replace("# Player = All", "Player = Error");

            var result = LogFileSettingsParser.Parse(template);

            Assert.Empty(result.Problems);
            Assert.True(result.Settings.Enabled);
            Assert.Equal(LogLevel.Error, result.Settings.CategoryLogLevels["Player"]);
        }

        [Fact]
        public void Should_apply_settings_when_their_lines_are_uncommented()
        {
            var template = LogFileSettingsTemplate.Create(new string[0])
                .Replace("# Directory = Logs", "Directory = Logs")
                .Replace("# Default = Warning, Error", "Default = Warning, Error")
                .Replace("# Global = Warning, Error", "Global = Warning, Error")
                .Replace("# Uncategorized = Warning, Error", "Uncategorized = Warning, Error");

            var result = LogFileSettingsParser.Parse(template);

            Assert.Empty(result.Problems);
            Assert.True(result.Settings.Directory.HasSome(out var directory));
            Assert.Equal("Logs", directory);
            Assert.Equal(LogLevel.Warning | LogLevel.Error, result.Settings.DefaultLogLevel);
            Assert.Equal(LogLevel.Warning | LogLevel.Error, result.Settings.GlobalLogLevel);
            Assert.Equal(LogLevel.Warning | LogLevel.Error, result.Settings.UncategorizedLogLevel);
        }

        [Fact]
        public void Should_leave_out_excluded_categories_ignoring_case_and_whitespace()
        {
            var template = LogFileSettingsTemplate.Create(
                new[] { "Player", "Uncategorized", "Global", "Inventory" },
                new[] { "uncategorized", " Global ", "Weather" });

            var categoryLines = Lines(template)
                .SkipWhile(line => line != "[Categories]")
                .Skip(1)
                .ToArray();

            Assert.Equal(new[] { "# Inventory = All", "# Player = All" }, categoryLines);
        }

        [Fact]
        public void Should_say_when_all_categories_are_excluded()
        {
            var template = LogFileSettingsTemplate.Create(new[] { "Uncategorized" }, new[] { "Uncategorized" });

            Assert.Contains("# No categories found.", template);
        }

        [Fact]
        public void Should_throw_when_excluded_categories_are_null()
        {
            Assert.Throws<ArgumentNullException>(() => LogFileSettingsTemplate.Create(new[] { "Player" }, null));
        }

        [Fact]
        public void Should_say_when_there_are_no_categories()
        {
            var template = LogFileSettingsTemplate.Create(new string[0]);

            Assert.Contains("# No categories found.", template);
        }

        [Theory]
        [InlineData("A = B")]
        [InlineData("[Player]")]
        [InlineData("#Player")]
        [InlineData(";Player")]
        public void Should_explain_names_that_cannot_be_categories(string name)
        {
            var template = LogFileSettingsTemplate.Create(new[] { name });

            Assert.Contains($"# '{name}' can't be set here", template);
            Assert.Empty(LogFileSettingsParser.Parse(template).Problems);
        }

        [Fact]
        public void Should_throw_when_categories_are_null()
        {
            Assert.Throws<ArgumentNullException>(() => LogFileSettingsTemplate.Create(null));
        }

        static string[] Lines(string text) =>
            text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
    }
}
