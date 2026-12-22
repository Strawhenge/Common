using System;
using System.Threading;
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
        static int _categoryReported;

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

        static LogLevel GetLogLevel()
        {
            var configured = _getLogLevel();

            if (Interlocked.Exchange(ref _categoryReported, 1) == 0)
                UnityLogLevelOverrides.ReportCategoryUsed(Category, configured);

            return UnityLogLevelOverrides.Current.GetCategoryLogLevel(Category, configured);
        }

        GlobalUnityLogger()
        {
        }

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message)
        {
            CategorizedLog.Log(LogType.Log, message, null);
        }

        public void LogWarning(string message)
        {
            CategorizedLog.Log(LogType.Warning, message, null);
        }

        public void LogError(string message)
        {
            CategorizedLog.Log(LogType.Error, message, null);
        }

        public void LogException(Exception exception)
        {
            CategorizedLog.LogException(exception, null);
        }
    }
}