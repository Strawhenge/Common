using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity
{
    /// <summary>
    /// Logs to Unity at a category's log level. Messages are marked as categorized,
    /// so <see cref="StrawhengeLogHandler"/> doesn't filter them again with the uncategorized level.
    /// </summary>
    class CategorizedUnityLogger : ILogger
    {
        readonly Object _context;
        readonly Func<LogLevel> _getLogLevel;

        /// <param name="context">Object the messages relate to, or null for none.</param>
        public CategorizedUnityLogger(Object context, Func<LogLevel> getLogLevel)
        {
            _context = context;
            _getLogLevel = getLogLevel;
        }

        public bool IsEnabled(LogLevel level) => _getLogLevel().HasFlag(level);

        public void LogInformation(string message)
        {
            if (IsEnabled(LogLevel.Information))
                CategorizedLog.Log(LogType.Log, message, _context);
        }

        public void LogWarning(string message)
        {
            if (IsEnabled(LogLevel.Warning))
                CategorizedLog.Log(LogType.Warning, message, _context);
        }

        public void LogError(string message)
        {
            if (IsEnabled(LogLevel.Error))
                CategorizedLog.Log(LogType.Error, message, _context);
        }

        public void LogException(Exception exception)
        {
            if (IsEnabled(LogLevel.Error))
                CategorizedLog.LogException(exception, _context);
        }
    }
}
