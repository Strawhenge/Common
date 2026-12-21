using Strawhenge.Common.Logging;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    [CreateAssetMenu(menuName = "Strawhenge/Common/Log Settings")]
    public class LogSettingsScriptableObject : ScriptableObject
    {
        [SerializeField] LogLevel _logLevel = LogLevel.All;

        public LogLevel LogLevel => _logLevel;
    }
}