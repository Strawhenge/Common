using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using FunctionalUtilities;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using UnityEngine;

namespace Strawhenge.Common.Unity.Logging
{
    /// <summary>
    /// Sets up logging for a game. Nothing here runs unless <see cref="Configure"/> is called;
    /// without it, Unity's logging is unchanged and loggers use the levels set in the game.
    /// </summary>
    /// <example>
    /// [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    /// static void InitializeLogging()
    /// {
    ///     LoggingSetup.Configure(
    ///         globalSettingResourcePath: "ScriptableObjects/Logging/Global",
    ///         uncategorizedSettingResourcePath: "ScriptableObjects/Logging/Uncategorized",
    ///         enableBuildFileLogs: true);
    /// }
    /// </example>
    public static class LoggingSetup
    {
        public const string ConfigFileName = "logging.ini";

        const string DefaultDirectoryName = "Logs";
        const string AssetExtension = ".asset";

        static readonly object CategoriesLock = new();
        static readonly HashSet<string> ReportedCategories = new(StringComparer.OrdinalIgnoreCase);

        static bool _isConfigured;
        static int _mainThreadId;
        static ILogHandler _unityLogHandler;
        static Func<LogLevel> _getConfiguredUncategorizedLogLevel = () => LogLevel.All;

        static LogFileSettings _fileSettings;
        static LogFileWriter _writer;
        static int _faultReported;

        /// <summary>
        /// Sets up logging. Call it once, as early as possible; the example above runs it before the first scene loads.
        /// <list type="bullet">
        /// <item>Applies the global settings' level to <see cref="GlobalUnityLogger"/>.</item>
        /// <item>Drops uncategorized messages (direct Debug calls, <see cref="UnityLogger"/>, and <see cref="LoggerScript"/>s
        /// without settings) below the uncategorized settings' level, in the editor and in builds. Exceptions are never dropped.</item>
        /// <item>In builds, adds "[context (instance ID)][type] " to each message in Player.log.</item>
        /// <item>In builds, if <paramref name="enableBuildFileLogs"/> is true and logging.ini next to the executable
        /// sets Enabled = true, applies its log levels and writes every message to a log file.</item>
        /// </list>
        /// In the editor, logging goes back to normal when Play Mode ends.
        /// </summary>
        /// <param name="globalSettingResourcePath">Path of the global settings asset inside a Resources folder.
        /// A missing asset is reported, and <see cref="LogLevel.All"/> is used.</param>
        /// <param name="uncategorizedSettingResourcePath">Path of the uncategorized settings asset inside a Resources folder.
        /// A missing asset is reported, and <see cref="LogLevel.All"/> is used.</param>
        /// <param name="enableBuildFileLogs">Whether builds read logging.ini and write log files.</param>
        public static void Configure(
            string globalSettingResourcePath,
            string uncategorizedSettingResourcePath,
            bool enableBuildFileLogs)
        {
            if (_isConfigured)
            {
                CategorizedLog.Log(LogType.Warning, "Logging is already configured; ignoring this call.", null);
                return;
            }

            _isConfigured = true;
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;

            InstallLogHandler();

            LoadSettings(globalSettingResourcePath, "Global")
                .Do(settings => GlobalUnityLogger.Configure(() => settings.LogLevel));

            if (LoadSettings(uncategorizedSettingResourcePath, "Uncategorized").HasSome(out var uncategorizedSettings))
                _getConfiguredUncategorizedLogLevel = () => uncategorizedSettings.LogLevel;

            if (Application.isEditor)
            {
                Application.quitting += ResetInEditor;
                return;
            }

            if (!enableBuildFileLogs)
                return;

            try
            {
                StartLogFile();
            }
            catch (Exception exception)
            {
                CategorizedLog.Log(LogType.Warning, $"Log file not started: {exception.Message}", null);
            }
        }

        static void InstallLogHandler()
        {
            _unityLogHandler = Debug.unityLogger.logHandler;

            Debug.unityLogger.logHandler = new StrawhengeLogHandler(
                _unityLogHandler,
                isMainThread: () => Thread.CurrentThread.ManagedThreadId == _mainThreadId,
                getUncategorizedLogLevel: GetUncategorizedLogLevel,
                addPrefixes: !Application.isEditor);
        }

        /// <summary>
        /// The log level for uncategorized messages: direct Debug calls, <see cref="UnityLogger"/>,
        /// and <see cref="LoggerScript"/>s without settings. <see cref="LogLevel.All"/> until configured.
        /// </summary>
        public static LogLevel UncategorizedLogLevel => GetUncategorizedLogLevel();

        static LogLevel GetUncategorizedLogLevel() =>
            UnityLogLevelOverrides.Current.GetUncategorizedLogLevel(_getConfiguredUncategorizedLogLevel());

        static Maybe<LogSettingsScriptableObject> LoadSettings(string resourcePath, string description)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                CategorizedLog.Log(LogType.Error, $"No resource path given for {description} log settings; using All.", null);
                return Maybe.None<LogSettingsScriptableObject>();
            }

            var path = resourcePath.Trim();
            if (path.EndsWith(AssetExtension, StringComparison.OrdinalIgnoreCase))
                path = path.Substring(0, path.Length - AssetExtension.Length);

            var settings = Resources.Load<LogSettingsScriptableObject>(path);

            if (settings == null)
            {
                CategorizedLog.Log(
                    LogType.Error,
                    $"{description} log settings not found at Resources path '{path}'; using All.",
                    null);
                return Maybe.None<LogSettingsScriptableObject>();
            }

            return settings;
        }

        static void ResetInEditor()
        {
            // Exiting Play Mode. Without this, filtering would carry on in Edit Mode
            // when domain reload is turned off in Enter Play Mode Options.
            Application.quitting -= ResetInEditor;

            if (Debug.unityLogger.logHandler is StrawhengeLogHandler)
                Debug.unityLogger.logHandler = _unityLogHandler;

            GlobalUnityLogger.Configure(() => LogLevel.All);
            _getConfiguredUncategorizedLogLevel = () => LogLevel.All;
            _isConfigured = false;
        }

        static void StartLogFile()
        {
            var gameDirectory = Path.GetDirectoryName(Application.dataPath);
            if (gameDirectory == null)
                return;
            
            var configPath = Path.Combine(gameDirectory, ConfigFileName);
            if (!File.Exists(configPath))
                return;

            var result = LogFileSettingsParser.Parse(File.ReadAllText(configPath));
            var settings = result.Settings;

            if (settings.Enabled)
            {
                var directory = settings.Directory
                    .Map(path => Path.Combine(gameDirectory, path))
                    .Reduce(() => Path.Combine(Application.persistentDataPath, DefaultDirectoryName));

                var logFilePath = LogFileRotation.PrepareNewFile(directory, settings.MaxFiles, DateTime.Now);

                _fileSettings = settings;
                _writer = LogFileWriter.Open(logFilePath);

                WriteHeader(configPath);

                UnityLogLevelOverrides.Configure(new LogLevelOverrides(settings));
                UnityLogLevelOverrides.CategoryUsed += OnCategoryUsed;
                Application.logMessageReceivedThreaded += OnLogMessageReceived;

                CategorizedLog.Log(LogType.Log, $"Writing log file to '{logFilePath}'.", null);
            }

            foreach (var problem in result.Problems)
                CategorizedLog.Log(LogType.Warning, $"{ConfigFileName}: {problem}", null);
        }

        static void WriteHeader(string configPath)
        {
            _writer.Write($"Log started: {Application.productName} {Application.version}, " +
                          $"Unity {Application.unityVersion}, {Application.platform}.");
            _writer.Write($"Settings: '{configPath}'.");
            _writer.Write("[Levels] Default: " +
                          (_fileSettings.DefaultLogLevel.HasValue
                              ? _fileSettings.DefaultLogLevel.Value.ToString()
                              : "not set, so categories without an entry use the levels set in the game") + ".");
            _writer.Write("[Levels] Global: " +
                          (_fileSettings.GlobalLogLevel.HasValue
                              ? _fileSettings.GlobalLogLevel.Value.ToString()
                              : _fileSettings.DefaultLogLevel.HasValue
                                  ? $"not set, so Default ({_fileSettings.DefaultLogLevel.Value})"
                                  : $"not set, so {GlobalUnityLogger.ConfiguredLogLevel} (set in the game)") + ".");
            _writer.Write("[Levels] Uncategorized: " +
                          (_fileSettings.UncategorizedLogLevel.HasValue
                              ? _fileSettings.UncategorizedLogLevel.Value.ToString()
                              : $"not set, so {_getConfiguredUncategorizedLogLevel()} (set in the game)") + ".");
            _writer.Write("[Categories]: " +
                          (_fileSettings.CategoryLogLevels.Any()
                              ? string.Join(", ", _fileSettings.CategoryLogLevels.Select(x => $"{x.Key} = {x.Value}"))
                              : "none") + ".");
        }

        static void OnCategoryUsed(string category, LogLevel configured)
        {
            lock (CategoriesLock)
            {
                if (!ReportedCategories.Add(category))
                    return;
            }

            var logLevel = UnityLogLevelOverrides.Current.GetCategoryLogLevel(category, configured);

            var source = _fileSettings.CategoryLogLevels.ContainsKey(category)
                ? "from [Categories]"
                : _fileSettings.DefaultLogLevel.HasValue
                    ? "from [Levels] Default"
                    : "set in the game";

            _writer.Write($"Category '{category}': {logLevel} ({source}).");
        }

        static void OnLogMessageReceived(string condition, string stackTrace, LogType logType)
        {
            string message;

            if (StrawhengeLogHandler.IsForwarding)
            {
                message = StrawhengeLogHandler.ForwardedPrefix + condition;
            }
            else
            {
                // Logged by Unity itself, without going through the log handler.
                var logLevel = UnityLogFormat.ToLogLevel(logType);
                if (logType != LogType.Exception &&
                    (GetUncategorizedLogLevel() & logLevel) != logLevel)
                    return;

                message = UnityLogFormat.GetPrefix(logType, Maybe.None<string>()) + condition;
            }

            _writer.Write(message, UnityLogFormat.IncludesStackTrace(logType) ? stackTrace : null);

            if (_writer.Fault.HasSome(out var fault) && Interlocked.Exchange(ref _faultReported, 1) == 0)
            {
                Application.logMessageReceivedThreaded -= OnLogMessageReceived;
                CategorizedLog.Log(LogType.Warning, $"Stopped writing log file: {fault.Message}", null);
            }
        }
    }
}
