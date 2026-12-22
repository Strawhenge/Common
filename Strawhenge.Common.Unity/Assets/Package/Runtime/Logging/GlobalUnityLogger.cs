using System;
using System.Threading;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity
{
    /// <summary>
    /// A logger for code without a game object, in the category <see cref="Category"/>.
    /// </summary>
    public static class GlobalUnityLogger
    {
        /// <summary>
        /// Name used for this logger in a log file's [Categories] section.
        /// </summary>
        public const string Category = "Global";

        static Func<LogLevel> _getLogLevel = () => LogLevel.All;
        static int _categoryReported;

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

        static LogLevel GetLogLevel()
        {
            var configured = _getLogLevel();

            if (Interlocked.Exchange(ref _categoryReported, 1) == 0)
                UnityLogLevelOverrides.ReportCategoryUsed(Category, configured);

            return UnityLogLevelOverrides.Current.GetCategoryLogLevel(Category, configured);
        }
    }
}