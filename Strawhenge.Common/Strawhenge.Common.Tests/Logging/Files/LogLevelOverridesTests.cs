using System;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using Xunit;

namespace Strawhenge.Common.Tests.Logging.Files
{
    public class LogLevelOverridesTests
    {
        const LogLevel Configured = LogLevel.Information | LogLevel.Error;

        [Fact]
        public void Should_use_category_entry()
        {
            var overrides = Create("[Levels]\nDefault = Warning\n[Categories]\nPlayer = Error");

            Assert.Equal(LogLevel.Error, overrides.GetCategoryLogLevel("Player", Configured));
        }

        [Fact]
        public void Should_use_category_entry_that_turns_logging_off()
        {
            var overrides = Create("[Categories]\nPlayer = None");

            Assert.Equal(LogLevel.None, overrides.GetCategoryLogLevel("Player", Configured));
        }

        [Fact]
        public void Should_use_default_for_category_without_entry()
        {
            var overrides = Create("[Levels]\nDefault = Warning\n[Categories]\nPlayer = Error");

            Assert.Equal(LogLevel.Warning, overrides.GetCategoryLogLevel("Inventory", Configured));
        }

        [Fact]
        public void Should_use_default_for_logger_without_category()
        {
            var overrides = Create("[Levels]\nDefault = Warning\n[Categories]\nPlayer = Error");

            Assert.Equal(LogLevel.Warning, overrides.GetDefaultLogLevel(Configured));
        }

        [Fact]
        public void Should_use_configured_level_for_logger_without_category_when_there_is_no_default()
        {
            var overrides = Create("[Categories]\nPlayer = Error");

            Assert.Equal(Configured, overrides.GetDefaultLogLevel(Configured));
        }

        [Fact]
        public void Should_throw_when_category_is_null()
        {
            var overrides = Create("[Levels]\nDefault = Warning");

            Assert.Throws<ArgumentNullException>(() => overrides.GetCategoryLogLevel(null, Configured));
        }

        [Fact]
        public void Should_use_configured_level_for_category_without_entry_or_default()
        {
            var overrides = Create("[Categories]\nPlayer = Error");

            Assert.Equal(Configured, overrides.GetCategoryLogLevel("Inventory", Configured));
        }

        [Fact]
        public void Should_use_uncategorized_entry()
        {
            var overrides = Create("[Levels]\nDefault = Warning\nUncategorized = Error");

            Assert.Equal(LogLevel.Error, overrides.GetUncategorizedLogLevel(Configured));
        }

        [Fact]
        public void Should_not_apply_default_to_uncategorized()
        {
            var overrides = Create("[Levels]\nDefault = Warning");

            Assert.Equal(Configured, overrides.GetUncategorizedLogLevel(Configured));
        }

        [Fact]
        public void Should_not_treat_a_category_named_uncategorized_as_uncategorized()
        {
            var overrides = Create("[Categories]\nUncategorized = Error");

            Assert.Equal(Configured, overrides.GetUncategorizedLogLevel(Configured));
        }

        [Fact]
        public void Should_use_configured_levels_when_settings_are_not_enabled()
        {
            var overrides = Create(
                "Enabled = false\n[Levels]\nDefault = Warning\nUncategorized = Error\n[Categories]\nPlayer = None",
                enable: false);

            Assert.Equal(Configured, overrides.GetCategoryLogLevel("Player", Configured));
            Assert.Equal(Configured, overrides.GetCategoryLogLevel("Inventory", Configured));
            Assert.Equal(Configured, overrides.GetDefaultLogLevel(Configured));
            Assert.Equal(Configured, overrides.GetUncategorizedLogLevel(Configured));
        }

        [Fact]
        public void Should_use_configured_levels_when_there_are_no_overrides()
        {
            Assert.Equal(Configured, LogLevelOverrides.None.GetCategoryLogLevel("Player", Configured));
            Assert.Equal(Configured, LogLevelOverrides.None.GetDefaultLogLevel(Configured));
            Assert.Equal(Configured, LogLevelOverrides.None.GetUncategorizedLogLevel(Configured));
        }

        static LogLevelOverrides Create(string text, bool enable = true)
        {
            var result = LogFileSettingsParser.Parse(enable ? "Enabled = true\n" + text : text);
            Assert.Empty(result.Problems);
            return new LogLevelOverrides(result.Settings);
        }
    }
}
