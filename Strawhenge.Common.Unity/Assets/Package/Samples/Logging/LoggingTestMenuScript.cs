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
            _loggerTypeSelect.AddOptions(LoggerTypes.ToList());
            _loggerTypeSelect.onValueChanged.AddListener(OnLoggerTypeChanged);
        }

        void OnDestroy()
        {
            _loggerTypeSelect.onValueChanged.RemoveListener(OnLoggerTypeChanged);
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
    }
}