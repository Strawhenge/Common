using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity
{
    public class UnityLogger : ILogger
    {
        readonly Object _context;

        public UnityLogger(Object context)
        {
            _context = context;
        }

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message)
        {
            CategorizedLog.Log(LogType.Log, message, _context);
        }

        public void LogWarning(string message)
        {
            CategorizedLog.Log(LogType.Warning, message, _context);
        }

        public void LogError(string message)
        {
            CategorizedLog.Log(LogType.Error, message, _context);
        }

        public void LogException(Exception exception)
        {
            CategorizedLog.LogException(exception, _context);
        }
    }
}