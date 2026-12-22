using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Strawhenge.Common.Unity
{
    public class LoggingTestMenuScript : MonoBehaviour
    {
        const string GlobalUnityLogger = "GlobalUnityLogger";
        const string LoggerScriptWithSettings = "LoggerScript (with settings)";
        const string LoggerScriptWithoutSettings = "LoggerScript (without settings)";
        const string UnityLoggerInstance = "UnityLogger instance";
        const string DebugLogWithContext = "Debug.Log (with context)";
        const string DebugLogWithoutContext = "Debug.Log (without context)";
        const string UnhandledException = "Unhandled exception";

        [SerializeField] LoggingTestScript _loggingTest;
        [SerializeField] Dropdown _loggerTypeSelect;
        [SerializeField] InputField _messageTextbox;
        [SerializeField] Button _informationButton;
        [SerializeField] Button _warningButton;
        [SerializeField] Button _errorButton;
        [SerializeField] Button _exceptionButton;
        [SerializeField] Button _throwButton;

        static readonly string[] LoggerTypes = new[]
        {
            GlobalUnityLogger,
            LoggerScriptWithSettings,
            LoggerScriptWithoutSettings,
            UnityLoggerInstance,
            DebugLogWithContext,
            DebugLogWithoutContext,
            UnhandledException
        };

        void Awake()
        {
            if (_loggingTest == null)
                _loggingTest = FindObjectOfType<LoggingTestScript>();

            _loggerTypeSelect.AddOptions(LoggerTypes.ToList());
            _loggerTypeSelect.onValueChanged.AddListener(OnLoggerTypeChanged);

            _informationButton.onClick.AddListener(OnLogInformation);
            _warningButton.onClick.AddListener(OnLogWarning);
            _errorButton.onClick.AddListener(OnLogError);
            _exceptionButton.onClick.AddListener(OnLogException);

            _throwButton.onClick.AddListener(OnThrowException);
        }

        void OnDestroy()
        {
            _loggerTypeSelect.onValueChanged.RemoveListener(OnLoggerTypeChanged);

            _informationButton.onClick.RemoveListener(OnLogInformation);
            _warningButton.onClick.RemoveListener(OnLogWarning);
            _errorButton.onClick.RemoveListener(OnLogError);
            _exceptionButton.onClick.RemoveListener(OnLogException);

            _throwButton.onClick.RemoveListener(OnThrowException);
        }

        void OnLoggerTypeChanged(int index)
        {
            if (LoggerTypes[index] == UnhandledException)
            {
                _informationButton.gameObject.SetActive(false);
                _warningButton.gameObject.SetActive(false);
                _errorButton.gameObject.SetActive(false);
                _exceptionButton.gameObject.SetActive(false);
                _throwButton.gameObject.SetActive(true);
            }
            else
            {
                _informationButton.gameObject.SetActive(true);
                _warningButton.gameObject.SetActive(true);
                _errorButton.gameObject.SetActive(true);
                _exceptionButton.gameObject.SetActive(true);
                _throwButton.gameObject.SetActive(false);
            }
        }

        void OnLogInformation() => Log(LogType.Log);

        void OnLogWarning() => Log(LogType.Warning);

        void OnLogError() => Log(LogType.Error);

        void OnLogException() => Log(LogType.Exception);

        void OnThrowException()
        {
            _loggingTest.ThrowUnhandledException(_messageTextbox.text);
        }

        void Log(LogType type)
        {
            switch (LoggerTypes[_loggerTypeSelect.value])
            {
                case GlobalUnityLogger:
                    _loggingTest.LogWithGlobalUnityLogger(type, _messageTextbox.text);
                    break;

                case LoggerScriptWithSettings:
                    _loggingTest.LogWithLoggerScript(type, _messageTextbox.text, withSettings: true);
                    break;

                case LoggerScriptWithoutSettings:
                    _loggingTest.LogWithLoggerScript(type, _messageTextbox.text, withSettings: false);
                    break;

                case UnityLoggerInstance:
                    _loggingTest.LogWithUnityLoggerInstance(type, _messageTextbox.text);
                    break;

                case DebugLogWithContext:
                    _loggingTest.LogWithDebugLog(type, _messageTextbox.text, withContext: true);
                    break;

                case DebugLogWithoutContext:
                    _loggingTest.LogWithDebugLog(type, _messageTextbox.text, withContext: false);
                    break;
            }
        }
    }
}