using System;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using UnityEngine;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// The log level overrides used by <see cref="LoggerScript"/>, <see cref="GlobalUnityLogger"/> and uncategorized messages.
    /// None until configured, so the levels set in the game are used.
    /// </summary>
    public static class UnityLogLevelOverrides
    {
        static volatile LogLevelOverrides _current = LogLevelOverrides.None;

        public static LogLevelOverrides Current => _current;

        internal static void Configure(LogLevelOverrides overrides)
        {
            if (overrides == null)
            {
                Debug.LogError("Cannot configure Unity log level overrides with null overrides.");
                return;
            }

            _current = overrides;
        }

        /// <summary>
        /// Raised when a logger for a category is created, with the level configured in the game.
        /// The log file uses this to record each category's levels.
        /// </summary>
        internal static event Action<string, LogLevel> CategoryUsed;

        internal static void ReportCategoryUsed(string category, LogLevel configured) =>
            CategoryUsed?.Invoke(category, configured);
    }
}
