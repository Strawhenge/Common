using Strawhenge.Common.Logging;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    [CreateAssetMenu(menuName = "Strawhenge/Common/Log Settings")]
    public class LogSettingsScriptableObject : ScriptableObject
    {
        [SerializeField] LogLevel _logLevel = LogLevel.All;

        [SerializeField, Tooltip("Name used for this group of loggers in a log file's [Categories] section. Uses the asset's name if empty.")]
        string _category;

        public LogLevel LogLevel => _logLevel;

        public string Category => string.IsNullOrWhiteSpace(_category)
            ? name
            : _category.Trim();
    }
}