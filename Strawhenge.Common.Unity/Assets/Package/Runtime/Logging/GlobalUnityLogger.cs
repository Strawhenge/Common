using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// A logger for code without a game object. Its level comes from the global settings given to
    /// <see cref="LoggingSetup"/>, overridden in builds by [Levels] Global in a log file's settings.
    /// </summary>
    public static class GlobalUnityLogger
    {
        static Func<LogLevel> _getLogLevel = () => LogLevel.All;

        internal static void Configure(Func<LogLevel> getLogLevel)
        {
            if (getLogLevel == null)
            {
                Debug.LogError("Cannot configure Unity logger with null log level function.");
                return;
            }
            
            _getLogLevel = getLogLevel;
        }

        public static ILogger Instance { get; } = new CategorizedUnityLogger(context: null, GetLogLevel);

        /// <summary>
        /// The level from the global settings, before any log file override.
        /// </summary>
        internal static LogLevel ConfiguredLogLevel => _getLogLevel();

        static LogLevel GetLogLevel() => UnityLogLevelOverrides.Current.GetGlobalLogLevel(_getLogLevel());
    }
}