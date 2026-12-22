using Strawhenge.Common.Logging;
using UnityEngine;

namespace Strawhenge.Common.Unity.Logging
{
    [CreateAssetMenu(menuName = "Strawhenge/Common/Log Settings")]
    public class LogSettingsScriptableObject : ScriptableObject
    {
        [SerializeField] LogLevel _logLevel = LogLevel.All;

        public LogLevel LogLevel => _logLevel;

        /// <summary>
        /// Name used for this group of loggers in a log file's [Categories] section: the asset's name.
        /// </summary>
        public string Category => name;
    }
}