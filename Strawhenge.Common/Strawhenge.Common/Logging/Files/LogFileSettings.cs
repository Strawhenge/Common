using System;
using System.Collections.Generic;
using FunctionalUtilities;

namespace Strawhenge.Common.Logging.Files
{
    public class LogFileSettings
    {
        public const int DefaultMaxFiles = 10;

        public static LogFileSettings Default { get; } = new LogFileSettings(
            enabled: false,
            directory: null,
            maxFiles: DefaultMaxFiles,
            defaultLogLevel: null,
            globalLogLevel: null,
            uncategorizedLogLevel: null,
            categoryLogLevels: new Dictionary<string, LogLevel>());

        readonly Dictionary<string, LogLevel> _categoryLogLevels;

        public LogFileSettings(
            bool enabled,
            string directory,
            int maxFiles,
            LogLevel? defaultLogLevel,
            LogLevel? globalLogLevel,
            LogLevel? uncategorizedLogLevel,
            IReadOnlyDictionary<string, LogLevel> categoryLogLevels)
        {
            if (maxFiles < 1)
                throw new ArgumentOutOfRangeException(nameof(maxFiles), maxFiles, "Must be at least 1.");

            Enabled = enabled;
            Directory = string.IsNullOrWhiteSpace(directory)
                ? Maybe.None<string>()
                : Maybe.Some(directory.Trim());
            MaxFiles = maxFiles;
            DefaultLogLevel = defaultLogLevel;
            GlobalLogLevel = globalLogLevel;
            UncategorizedLogLevel = uncategorizedLogLevel;

            _categoryLogLevels = new Dictionary<string, LogLevel>(StringComparer.OrdinalIgnoreCase);
            if (categoryLogLevels != null)
            {
                foreach (var pair in categoryLogLevels)
                    _categoryLogLevels[pair.Key] = pair.Value;
            }
        }

        public bool Enabled { get; }

        /// <summary>
        /// Directory to write log files to, or none when not set (the caller chooses a default).
        /// </summary>
        public Maybe<string> Directory { get; }

        /// <summary>
        /// Number of log files to keep, including the current run's.
        /// </summary>
        public int MaxFiles { get; }

        /// <summary>
        /// Log levels for any category without its own entry, and for the global logger without [Levels] Global,
        /// or null to leave them as configured in the game.
        /// </summary>
        public LogLevel? DefaultLogLevel { get; }

        /// <summary>
        /// Log levels for messages that don't come through <see cref="ILogger"/> (direct Debug.Log calls), or null to leave them unchanged.
        /// </summary>
        public LogLevel? UncategorizedLogLevel { get; }

        /// <summary>
        /// Log levels for the global logger, or null to use <see cref="DefaultLogLevel"/>.
        /// </summary>
        public LogLevel? GlobalLogLevel { get; }

        public IReadOnlyDictionary<string, LogLevel> CategoryLogLevels => _categoryLogLevels;

        /// <summary>
        /// Log levels for a category: its own entry, otherwise <see cref="DefaultLogLevel"/>, otherwise null (no override).
        /// Category names are case insensitive.
        /// </summary>
        public LogLevel? GetCategoryLogLevel(string category)
        {
            if (category != null && _categoryLogLevels.TryGetValue(category, out var logLevel))
                return logLevel;

            return DefaultLogLevel;
        }
    }
}
