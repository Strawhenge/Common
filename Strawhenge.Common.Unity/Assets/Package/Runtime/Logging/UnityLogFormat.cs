using FunctionalUtilities;
using Strawhenge.Common.Logging;
using UnityEngine;

namespace Strawhenge.Common.Unity.Logging
{
    static class UnityLogFormat
    {
        public static LogLevel ToLogLevel(LogType logType)
        {
            switch (logType)
            {
                case LogType.Log:
                    return LogLevel.Information;
                case LogType.Warning:
                    return LogLevel.Warning;
                default:
                    return LogLevel.Error;
            }
        }

        public static string GetLabel(LogType logType)
        {
            switch (logType)
            {
                case LogType.Log:
                    return "Information";
                default:
                    return logType.ToString();
            }
        }

        public static bool IncludesStackTrace(LogType logType) =>
            logType == LogType.Error || logType == LogType.Assert || logType == LogType.Exception;

        /// <summary>
        /// "[Player (-43244)][Information] " with a context, or "[Information] " without one.
        /// </summary>
        public static string GetPrefix(LogType logType, Maybe<string> context) =>
            context.HasSome(out var name)
                ? $"[{name}][{GetLabel(logType)}] "
                : $"[{GetLabel(logType)}] ";

        /// <summary>
        /// The context's name and instance ID. None when there's no context, it has been destroyed,
        /// or this isn't the main thread, as Unity only allows reading names there.
        /// </summary>
        public static Maybe<string> DescribeContext(Object context, bool isMainThread)
        {
            if (!isMainThread || context == null)
                return Maybe.None<string>();

            return $"{context.name} ({context.GetInstanceID()})";
        }
    }
}
