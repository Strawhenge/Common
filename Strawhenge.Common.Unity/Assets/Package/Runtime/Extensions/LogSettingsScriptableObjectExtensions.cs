using System;
using Strawhenge.Common.Logging;

namespace Strawhenge.Common.Unity
{
    public static class LogSettingsScriptableObjectExtensions
    {
        /// <summary>
        /// Gets the log level for loggers using these settings, with <see cref="UnityLogLevelOverrides"/> applied.
        /// Works when the settings aren't assigned: those loggers use the default level over <see cref="LogLevel.All"/>.
        /// Read the settings on the main thread; the returned function can be called from any thread.
        /// </summary>
        public static Func<LogLevel> CreateGetLogLevel(this LogSettingsScriptableObject settings)
        {
            if (settings == null)
                return () => UnityLogLevelOverrides.Current.GetDefaultLogLevel(LogLevel.All);

            var category = settings.Category;

            return () => UnityLogLevelOverrides.Current.GetCategoryLogLevel(category, settings.LogLevel);
        }
    }
}
