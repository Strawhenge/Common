using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using FunctionalUtilities;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Logging.Files;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    /// <summary>
    /// Runs at startup in builds (never in the editor). Installs <see cref="StrawhengeLogHandler"/>, so Player.log
    /// shows each message's context and type. If logging.ini next to the game's executable sets Enabled = true,
    /// also applies its log levels and writes every message Unity logs to a log file.
    /// </summary>
    static class LogFileBootstrap
    {
        public const string ConfigFileName = "logging.ini";
        const string DefaultDirectoryName = "Logs";

        static readonly object CategoriesLock = new object();
        static readonly HashSet<string> ReportedCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        static int _mainThreadId;
        static LogFileSettings _settings;
        static LogFileWriter _writer;
        static int _faultReported;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize()
        {
            if (Application.isEditor)
                return;

            _mainThreadId = Thread.CurrentThread.ManagedThreadId;

            Debug.unityLogger.logHandler = new StrawhengeLogHandler(
                Debug.unityLogger.logHandler,
                isMainThread: () => Thread.CurrentThread.ManagedThreadId == _mainThreadId,
                getUncategorizedLogLevel: () => UnityLogLevelOverrides.Current.GetUncategorizedLogLevel(LogLevel.All));

            try
            {
                StartLogFile();
            }
            catch (Exception exception)
            {
                CategorizedLog.Log(LogType.Warning, $"Log file not started: {exception.Message}", null);
            }
        }

        static void StartLogFile()
        {
            var gameDirectory = Path.GetDirectoryName(Application.dataPath);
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

                _settings = settings;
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
                          (_settings.DefaultLogLevel.HasValue
                              ? _settings.DefaultLogLevel.Value.ToString()
                              : "not set, so categories without an entry use the levels set in the game") + ".");
            _writer.Write("[Levels] Uncategorized: " +
                          (_settings.UncategorizedLogLevel.HasValue
                              ? _settings.UncategorizedLogLevel.Value.ToString()
                              : "not set, so All") + ".");
            _writer.Write("[Categories]: " +
                          (_settings.CategoryLogLevels.Any()
                              ? string.Join(", ", _settings.CategoryLogLevels.Select(x => $"{x.Key} = {x.Value}"))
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

            var source = _settings.CategoryLogLevels.ContainsKey(category)
                ? "from [Categories]"
                : _settings.DefaultLogLevel.HasValue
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
                if (logType != LogType.Exception &&
                    !UnityLogLevelOverrides.Current
                        .GetUncategorizedLogLevel(LogLevel.All)
                        .HasFlag(UnityLogFormat.ToLogLevel(logType)))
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
