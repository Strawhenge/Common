using System;
using FunctionalUtilities;
using Strawhenge.Common.Logging;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// Wraps Unity's log handler. Optionally adds "[context][type] " to messages, and drops uncategorized messages
    /// (direct Debug.Log calls) below the uncategorized log level. Exceptions are never dropped.
    /// </summary>
    class StrawhengeLogHandler : ILogHandler
    {
        [ThreadStatic] static bool _isForwarding;
        [ThreadStatic] static string _forwardedPrefix;

        /// <summary>
        /// True while a message from this handler is being passed to Unity's handler, on the thread logging it.
        /// </summary>
        public static bool IsForwarding => _isForwarding;

        /// <summary>
        /// While forwarding, the prefix that Unity's message is missing: empty for messages, which are already
        /// prefixed, or the prefix for exceptions, which Unity formats itself.
        /// </summary>
        public static string ForwardedPrefix => _forwardedPrefix ?? string.Empty;

        readonly ILogHandler _innerHandler;
        readonly Func<bool> _isMainThread;
        readonly Func<LogLevel> _getUncategorizedLogLevel;
        readonly bool _addPrefixes;

        public StrawhengeLogHandler(
            ILogHandler innerHandler,
            Func<bool> isMainThread,
            Func<LogLevel> getUncategorizedLogLevel,
            bool addPrefixes)
        {
            _innerHandler = innerHandler;
            _isMainThread = isMainThread;
            _getUncategorizedLogLevel = getUncategorizedLogLevel;
            _addPrefixes = addPrefixes;
        }

        public void LogFormat(LogType logType, Object context, string format, params object[] args)
        {
            if (!CategorizedLog.IsActive)
            {
                var logLevel = UnityLogFormat.ToLogLevel(logType);
                if ((_getUncategorizedLogLevel() & logLevel) != logLevel)
                    return;
            }

            var message = _addPrefixes
                ? UnityLogFormat.GetPrefix(logType, DescribeContext(context)) + Format(format, args)
                : Format(format, args);

            Forward(string.Empty, () => _innerHandler.LogFormat(logType, context, "{0}", message));
        }

        public void LogException(Exception exception, Object context)
        {
            var prefix = _addPrefixes
                ? UnityLogFormat.GetPrefix(LogType.Exception, DescribeContext(context))
                : string.Empty;

            Forward(prefix, () => _innerHandler.LogException(exception, context));
        }

        Maybe<string> DescribeContext(Object context) =>
            UnityLogFormat.DescribeContext(context, _isMainThread());

        static string Format(string format, object[] args)
        {
            if (args == null || args.Length == 0)
                return format;

            try
            {
                return string.Format(format, args);
            }
            catch (FormatException)
            {
                return format;
            }
        }

        static void Forward(string prefix, Action forward)
        {
            var wasForwarding = _isForwarding;
            var previousPrefix = _forwardedPrefix;

            _isForwarding = true;
            _forwardedPrefix = prefix;

            try
            {
                forward();
            }
            finally
            {
                _isForwarding = wasForwarding;
                _forwardedPrefix = previousPrefix;
            }
        }
    }
}