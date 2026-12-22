using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity
{
    public class GlobalUnityLogger : ILogger
    {
        /// <summary>
        /// Name used for this logger in a log file's [Categories] section.
        /// </summary>
        public const string Category = "Global";

        static Func<LogLevel> _getLogLevel = () => LogLevel.All;

        public static void Configure(Func<LogLevel> getLogLevel)
        {
            if (getLogLevel == null)
            {
                Debug.LogError("Cannot configure Unity logger with null log level function.");
                return;
            }
            
            _getLogLevel = getLogLevel;
        }

        public static ILogger Instance { get; } = new LogLevelsDecorator(new GlobalUnityLogger(), GetLogLevel);

        static LogLevel GetLogLevel() => UnityLogLevelOverrides.Current.GetCategoryLogLevel(Category, _getLogLevel());

        GlobalUnityLogger()
        {
        }

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message)
        {
            Debug.Log(message);
        }

        public void LogWarning(string message)
        {
            Debug.LogWarning(message);
        }

        public void LogError(string message)
        {
            Debug.LogError(message);
        }

        public void LogException(Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}