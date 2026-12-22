using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity.Logging
{
    public class LoggerScript : MonoBehaviour
    {
        [SerializeField] LogSettingsScriptableObject _settings;

        ILogger _logger;

        public ILogger Logger => _logger ??= CreateLogger();

        void Awake()
        {
            _logger ??= CreateLogger();
        }

        ILogger CreateLogger()
        {
            // Without settings, the logger is uncategorized, so the uncategorized log level applies.
            if (_settings == null)
                return new UnityLogger(gameObject);

            return new CategorizedUnityLogger(gameObject, _settings.CreateGetLogLevel());
        }
    }
}