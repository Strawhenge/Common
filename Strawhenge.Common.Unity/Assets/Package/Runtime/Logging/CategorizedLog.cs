using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// Logs to Unity for messages that have already been through a category's log level,
    /// so <see cref="StrawhengeLogHandler"/> doesn't filter them again as uncategorized.
    /// </summary>
    static class CategorizedLog
    {
        [ThreadStatic] static bool _isActive;

        public static bool IsActive => _isActive;

        public static void Log(LogType logType, string message, Object context)
        {
            var wasActive = _isActive;
            _isActive = true;

            try
            {
                Debug.unityLogger.Log(logType, (object)message, context);
            }
            finally
            {
                _isActive = wasActive;
            }
        }

        public static void LogException(Exception exception, Object context)
        {
            var wasActive = _isActive;
            _isActive = true;

            try
            {
                Debug.LogException(exception, context);
            }
            finally
            {
                _isActive = wasActive;
            }
        }

        /// <summary>
        /// Runs <paramref name="log"/> as categorized. For tests that use their own log handler.
        /// </summary>
        internal static void Invoke(Action log)
        {
            var wasActive = _isActive;
            _isActive = true;

            try
            {
                log();
            }
            finally
            {
                _isActive = wasActive;
            }
        }
    }
}
