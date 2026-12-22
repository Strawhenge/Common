using System;

namespace Strawhenge.Common.Logging.Files
{
    /// <summary>
    /// Applies the log levels from a log file's settings over the levels configured in the game.
    /// When the settings aren't enabled, the configured levels are always used.
    /// </summary>
    public class LogLevelOverrides
    {
        public static LogLevelOverrides None { get; } = new LogLevelOverrides(LogFileSettings.Default);

        readonly LogFileSettings _settings;

        public LogLevelOverrides(LogFileSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// The category's entry under [Categories], otherwise [Levels] Default, otherwise <paramref name="configured"/>.
        /// </summary>
        public LogLevel GetCategoryLogLevel(string category, LogLevel configured)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            return _settings.Enabled
                ? _settings.GetCategoryLogLevel(category) ?? configured
                : configured;
        }

        /// <summary>
        /// [Levels] Global, otherwise [Levels] Default, otherwise <paramref name="configured"/>. For the global logger.
        /// </summary>
        public LogLevel GetGlobalLogLevel(LogLevel configured) =>
            _settings.Enabled
                ? _settings.GlobalLogLevel ?? _settings.DefaultLogLevel ?? configured
                : configured;

        /// <summary>
        /// [Levels] Uncategorized, otherwise <paramref name="configured"/>.
        /// For messages that don't come through <see cref="ILogger"/>, such as direct Debug.Log calls.
        /// </summary>
        public LogLevel GetUncategorizedLogLevel(LogLevel configured) =>
            _settings.Enabled
                ? _settings.UncategorizedLogLevel ?? configured
                : configured;
    }
}
