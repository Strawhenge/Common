using Strawhenge.Common.Logging.Files;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    /// <summary>
    /// The log level overrides used by <see cref="LoggerScript"/> and <see cref="GlobalUnityLogger"/>.
    /// None until configured, so the levels set in the game are used.
    /// </summary>
    public static class UnityLogLevelOverrides
    {
        static volatile LogLevelOverrides _current = LogLevelOverrides.None;

        public static LogLevelOverrides Current => _current;

        public static void Configure(LogLevelOverrides overrides)
        {
            if (overrides == null)
            {
                Debug.LogError("Cannot configure Unity log level overrides with null overrides.");
                return;
            }

            _current = overrides;
        }
    }
}
