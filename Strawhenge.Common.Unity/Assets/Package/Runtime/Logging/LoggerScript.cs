using System;
using Strawhenge.Common.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity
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
            return new LogLevelsDecorator(
                innerLogger: new UnityLogger(gameObject),
                getLogLevel: CreateGetLogLevel());
        }

        Func<LogLevel> CreateGetLogLevel()
        {
            if (_settings == null)
                return () => UnityLogLevelOverrides.Current.GetDefaultLogLevel(LogLevel.All);

            var settings = _settings;
            var category = settings.Category;

            return () => UnityLogLevelOverrides.Current.GetCategoryLogLevel(category, settings.LogLevel);
        }
    }
}