using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// Logs to Unity as uncategorized, the same as a direct Debug call:
    /// once <see cref="LoggingSetup"/> is configured, the uncategorized log level applies.
    /// </summary>
    public class UnityLogger : ILogger
    {
        readonly Object _context;

        public UnityLogger(Object context)
        {
            _context = context;
        }

        public bool IsEnabled(LogLevel level) => (LoggingSetup.UncategorizedLogLevel & level) == level;

        public void LogInformation(string message)
        {
            Debug.Log(message, _context);
        }

        public void LogWarning(string message)
        {
            Debug.LogWarning(message, _context);
        }

        public void LogError(string message)
        {
            Debug.LogError(message, _context);
        }

        public void LogException(Exception exception)
        {
            Debug.LogException(exception, _context);
        }
    }
}
