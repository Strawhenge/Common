using FunctionalUtilities;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using Xunit;

namespace Strawhenge.Common.Tests.Logging.Files
{
    public class LogFileSettingsParserTests
    {
        [Fact]
        public void Should_use_defaults_when_text_is_empty()
        {
            var result = LogFileSettingsParser.Parse(string.Empty);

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
        public void Should_parse_all_settings()
        {
            var result = LogFileSettingsParser.Parse(
                "# Log file settings\n" +
                "Enabled = true\n" +
                "Directory = C:\\Logs\\My Game\n" +
                "MaxFiles = 3\n" +
                "\n" +
                "[Levels]\n" +
                "Default = Warning, Error\n" +
                "Global = Warning\n" +
                "Uncategorized = Error\n" +
                "\n" +
                "; Per category\n" +
                "[Categories]\n" +
                "Player = All\n" +
                "Inventory = Information, Warning, Error\n" +
                "Weather = None\n");

            Assert.Empty(result.Problems);

            var settings = result.Settings;
            Assert.True(settings.Enabled);
            Assert.True(settings.Directory.HasSome(out var directory));
            Assert.Equal("C:\\Logs\\My Game", directory);
            Assert.Equal(3, settings.MaxFiles);
            Assert.Equal(LogLevel.Warning | LogLevel.Error, settings.DefaultLogLevel);
            Assert.Equal(LogLevel.Warning, settings.GlobalLogLevel);
            Assert.Equal(LogLevel.Error, settings.UncategorizedLogLevel);
            Assert.Equal(3, settings.CategoryLogLevels.Count);
            Assert.Equal(LogLevel.All, settings.CategoryLogLevels["Player"]);
            Assert.Equal(LogLevel.All, settings.CategoryLogLevels["Inventory"]);
            Assert.Equal(LogLevel.None, settings.CategoryLogLevels["Weather"]);
        }

        [Fact]
        public void Should_accept_windows_line_endings_case_insensitive_names_and_extra_whitespace()
        {
            var result = LogFileSettingsParser.Parse(
                "  maxfiles=5  \r\n" +
                "[ levels ]\r\n" +
                "DEFAULT =   information ,warning  \r\n");

            Assert.Empty(result.Problems);
            Assert.Equal(5, result.Settings.MaxFiles);
            Assert.Equal(LogLevel.Information | LogLevel.Warning, result.Settings.DefaultLogLevel);
        }

        [Fact]
        public void Should_look_up_categories_ignoring_case()
        {
            var settings = Parse("[Categories]\nPlayer = Error");

            Assert.Equal(LogLevel.Error, settings.GetCategoryLogLevel("player"));
        }

        [Fact]
        public void Should_fall_back_to_default_log_level_for_categories_not_listed()
        {
            var settings = Parse("[Levels]\nDefault = Warning\n[Categories]\nPlayer = Error");

            Assert.Equal(LogLevel.Error, settings.GetCategoryLogLevel("Player"));
            Assert.Equal(LogLevel.Warning, settings.GetCategoryLogLevel("Inventory"));
        }

        [Fact]
        public void Should_not_override_categories_not_listed_when_there_is_no_default()
        {
            var settings = Parse("[Categories]\nPlayer = Error");

            Assert.Null(settings.GetCategoryLogLevel("Inventory"));
            Assert.Null(settings.GetCategoryLogLevel(null));
        }

        [Fact]
        public void Should_report_unknown_log_level_and_leave_category_unset()
        {
            var result = LogFileSettingsParser.Parse("[Categories]\nPlayer = Warning, Debug");

            Assert.False(result.Settings.CategoryLogLevels.ContainsKey("Player"));
            AssertSingleProblem(result, "Line 2:", "'Debug' is not a log level");
        }

        [Fact]
        public void Should_report_empty_log_level()
        {
            var result = LogFileSettingsParser.Parse("[Levels]\nUncategorized =");

            Assert.Null(result.Settings.UncategorizedLogLevel);
            AssertSingleProblem(result, "Line 2:", "Uncategorized");
        }

        [Fact]
        public void Should_not_accept_numeric_log_levels()
        {
            var result = LogFileSettingsParser.Parse("[Levels]\nDefault = 7");

            Assert.Null(result.Settings.DefaultLogLevel);
            AssertSingleProblem(result, "Line 2:", "'7' is not a log level");
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-1")]
        [InlineData("ten")]
        public void Should_report_invalid_max_files_and_keep_default(string value)
        {
            var result = LogFileSettingsParser.Parse("MaxFiles = " + value);

            Assert.Equal(LogFileSettings.DefaultMaxFiles, result.Settings.MaxFiles);
            AssertSingleProblem(result, "Line 1:", "MaxFiles");
        }

        [Theory]
        [InlineData("Enabled = true", true)]
        [InlineData("enabled = TRUE", true)]
        [InlineData("Enabled = false", false)]
        [InlineData("# Enabled = true", false)]
        [InlineData("MaxFiles = 3", false)]
        public void Should_only_enable_logging_when_enabled_is_set_to_true(string text, bool expected)
        {
            var settings = Parse(text);

            Assert.Equal(expected, settings.Enabled);
        }

        [Fact]
        public void Should_report_invalid_enabled_and_keep_default()
        {
            var result = LogFileSettingsParser.Parse("Enabled = maybe");

            Assert.False(result.Settings.Enabled);
            AssertSingleProblem(result, "Line 1:", "Enabled");
        }

        [Fact]
        public void Should_treat_empty_directory_as_not_set()
        {
            var settings = Parse("Directory =   ");

            Assert.False(settings.Directory.HasSome());
        }

        [Fact]
        public void Should_report_unknown_setting()
        {
            var result = LogFileSettingsParser.Parse("Enabled = true\nMaxFile = 3");

            AssertSingleProblem(result, "Line 2:", "Unknown setting 'MaxFile'");
        }

        [Fact]
        public void Should_report_category_put_under_levels()
        {
            var result = LogFileSettingsParser.Parse("[Levels]\nPlayer = All");

            Assert.Empty(result.Settings.CategoryLogLevels);
            AssertSingleProblem(result, "Line 2:", "[Categories]");
        }

        [Fact]
        public void Should_report_unknown_section_and_ignore_its_settings()
        {
            var result = LogFileSettingsParser.Parse(
                "[Category]\n" +
                "Player = All\n" +
                "[Categories]\n" +
                "Inventory = Error");

            Assert.False(result.Settings.CategoryLogLevels.ContainsKey("Player"));
            Assert.Equal(LogLevel.Error, result.Settings.CategoryLogLevels["Inventory"]);
            AssertSingleProblem(result, "Line 1:", "Unknown section '[Category]'");
        }

        [Fact]
        public void Should_report_line_without_equals()
        {
            var result = LogFileSettingsParser.Parse("Enabled = true\nPlayer All");

            AssertSingleProblem(result, "Line 2:", "Expected 'Key = Value'");
        }

        [Fact]
        public void Should_report_duplicate_setting_and_use_last_value()
        {
            var result = LogFileSettingsParser.Parse("[Categories]\nPlayer = Error\nplayer = Warning");

            Assert.Equal(LogLevel.Warning, result.Settings.CategoryLogLevels["Player"]);
            AssertSingleProblem(result, "Line 3:", "more than once");
        }

        [Fact]
        public void Should_allow_same_key_in_different_sections()
        {
            var result = LogFileSettingsParser.Parse("[Levels]\nDefault = Error\n[Categories]\nDefault = Warning");

            Assert.Empty(result.Problems);
            Assert.Equal(LogLevel.Error, result.Settings.DefaultLogLevel);
            Assert.Equal(LogLevel.Warning, result.Settings.CategoryLogLevels["Default"]);
        }

        [Fact]
        public void Should_keep_parsing_after_a_problem()
        {
            var result = LogFileSettingsParser.Parse("MaxFiles = none\n[Levels]\nDefault = Error");

            Assert.Single(result.Problems);
            Assert.Equal(LogLevel.Error, result.Settings.DefaultLogLevel);
        }

        [Fact]
        public void Should_treat_null_text_as_empty()
        {
            var result = LogFileSettingsParser.Parse(null);

            Assert.Empty(result.Problems);
            Assert.False(result.Settings.Enabled);
        }

        static LogFileSettings Parse(string text)
        {
            var result = LogFileSettingsParser.Parse(text);
            Assert.Empty(result.Problems);
            return result.Settings;
        }

        static void AssertSingleProblem(LogFileSettingsParseResult result, string linePrefix, string expectedText)
        {
            var problem = Assert.Single(result.Problems);
            Assert.StartsWith(linePrefix, problem);
            Assert.Contains(expectedText, problem);
        }
    }
}
