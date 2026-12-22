using System;
using Strawhenge.Common.Logging;

namespace Strawhenge.Common.Unity.Logging
{
    public static class LogSettingsScriptableObjectExtensions
    {
        /// <summary>
        /// Gets the log level for loggers using these settings, with <see cref="UnityLogLevelOverrides"/> applied.
        /// Read the settings on the main thread; the returned function can be called from any thread.
        /// </summary>
        public static Func<LogLevel> CreateGetLogLevel(this LogSettingsScriptableObject settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            // Read the category here, not inside the returned function. Category is the asset's name, and
            // Unity only allows reading names on the main thread, while the function runs on every log call,
            // on whichever thread is logging. Reading it once also avoids allocating a new string per call.
            var category = settings.Category;

            UnityLogLevelOverrides.ReportCategoryUsed(category, settings.LogLevel);

            return () => UnityLogLevelOverrides.Current.GetCategoryLogLevel(
                category,
                settings.LogLevel);
        }
    }
}
