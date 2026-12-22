using System;
using Strawhenge.Common.Unity.Logging;
using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;
using Object = UnityEngine.Object;

namespace Development.Logging
{
    public class LoggingTestScript : MonoBehaviour
    {
        [SerializeField] LoggerScript _loggerWithSettings;
        [SerializeField] LoggerScript _loggerWithoutSettings;

        public void LogWithGlobalUnityLogger(LogType logType, string message) =>
            Log(GlobalUnityLogger.Instance, logType, message);

        public void LogWithLoggerScript(LogType logType, string message, bool withSettings) =>
            Log(withSettings
                    ? _loggerWithSettings.Logger
                    : _loggerWithoutSettings.Logger,
                logType,
                message);

        public void LogWithUnityLoggerInstance(LogType logType, string message) =>
            Log(new UnityLogger(gameObject), logType, message);

        public void LogWithDebugLog(LogType logType, string message, bool withContext)
        {
            Object context = withContext ? this : null;

            switch (logType)
            {
                case LogType.Log:
                    Debug.Log(message, context);
                    break;

                case LogType.Warning:
                    Debug.LogWarning(message, context);
                    break;

                case LogType.Error:
                    Debug.LogError(message, context);
                    break;

                case LogType.Exception:
                    Debug.LogException(CatchException(message), context);
                    break;
            }
        }

        public void ThrowUnhandledException(string message)
        {
            throw new Exception(message);
        }

        void Log(ILogger logger, LogType logType, string message)
        {
            switch (logType)
            {
                case LogType.Log:
                    logger.LogInformation(message);
                    break;

                case LogType.Warning:
                    logger.LogWarning(message);
                    break;

                case LogType.Error:
                    logger.LogError(message);
                    break;

                case LogType.Exception:
                    logger.LogException(CatchException(message));
                    break;
            }
        }

        static Exception CatchException(string message)
        {
            try
            {
                throw new Exception(message);
            }
            catch (Exception exception)
            {
                return exception;
            }
        }
    }
}