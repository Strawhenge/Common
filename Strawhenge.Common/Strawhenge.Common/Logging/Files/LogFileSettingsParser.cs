using System;
using System.Collections.Generic;
using System.Globalization;

namespace Strawhenge.Common.Logging.Files
{
    /// <summary>
    /// Parses log file settings from INI style text. Problems are reported, never thrown;
    /// a setting with a bad value keeps its default.
    /// Logging is off unless the text sets <c>Enabled = true</c>.
    /// </summary>
    /// <example>
    /// # Comments start with # or ;
    /// Enabled = true
    /// Directory =
    /// MaxFiles = 10
    ///
    /// [Levels]
    /// Default = Warning, Error
    /// Global = Warning, Error
    /// Uncategorized = Error
    ///
    /// [Categories]
    /// Player = All
    /// </example>
    public static class LogFileSettingsParser
    {
        public const string LevelsSection = "Levels";
        public const string CategoriesSection = "Categories";

        public const string EnabledKey = "Enabled";
        public const string DirectoryKey = "Directory";
        public const string MaxFilesKey = "MaxFiles";
        public const string DefaultKey = "Default";
        public const string GlobalKey = "Global";
        public const string UncategorizedKey = "Uncategorized";

        public static LogFileSettingsParseResult Parse(string text)
        {
            var parser = new Parser();
            parser.ParseText(text ?? string.Empty);
            return parser.CreateResult();
        }

        class Parser
        {
            readonly List<string> _problems = new List<string>();
            readonly HashSet<string> _seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            readonly Dictionary<string, LogLevel> _categories =
                new Dictionary<string, LogLevel>(StringComparer.OrdinalIgnoreCase);

            bool _enabled = LogFileSettings.Default.Enabled;
            string _directory;
            int _maxFiles = LogFileSettings.DefaultMaxFiles;
            LogLevel? _defaultLogLevel;
            LogLevel? _globalLogLevel;
            LogLevel? _uncategorizedLogLevel;

            string _section = string.Empty;
            bool _skipSection;
            int _lineNumber;

            public void ParseText(string text)
            {
                var lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

                for (var i = 0; i < lines.Length; i++)
                {
                    _lineNumber = i + 1;
                    ParseLine(lines[i].Trim());
                }
            }

            public LogFileSettingsParseResult CreateResult()
            {
                var settings = new LogFileSettings(
                    _enabled, _directory, _maxFiles, _defaultLogLevel, _globalLogLevel, _uncategorizedLogLevel, _categories);

                return new LogFileSettingsParseResult(settings, _problems);
            }

            void ParseLine(string line)
            {
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                    return;

                if (line.StartsWith("["))
                {
                    ParseSection(line);
                    return;
                }

                if (_skipSection)
                    return;

                var separator = line.IndexOf('=');
                if (separator < 0)
                {
                    AddProblem($"Expected 'Key = Value' but found '{line}'.");
                    return;
                }

                var key = line.Substring(0, separator).Trim();
                var value = line.Substring(separator + 1).Trim();

                if (key.Length == 0)
                {
                    AddProblem("Missing a key before '='.");
                    return;
                }

                if (!_seenKeys.Add(_section + "/" + key))
                    AddProblem($"'{key}' is set more than once; the last value is used.");

                ParseSetting(key, value);
            }

            void ParseSection(string line)
            {
                if (!line.EndsWith("]"))
                {
                    AddProblem($"Expected a section like '[{LevelsSection}]' but found '{line}'.");
                    _skipSection = true;
                    return;
                }

                var name = line.Substring(1, line.Length - 2).Trim();

                if (IsKey(name, LevelsSection))
                    _section = LevelsSection;
                else if (IsKey(name, CategoriesSection))
                    _section = CategoriesSection;
                else
                {
                    AddProblem($"Unknown section '[{name}]'; its settings are ignored. " +
                               $"Expected [{LevelsSection}] or [{CategoriesSection}].");
                    _skipSection = true;
                    return;
                }

                _skipSection = false;
            }

            void ParseSetting(string key, string value)
            {
                if (_section == LevelsSection)
                    ParseLevelsSetting(key, value);
                else if (_section == CategoriesSection)
                    ParseCategorySetting(key, value);
                else
                    ParseGeneralSetting(key, value);
            }

            void ParseGeneralSetting(string key, string value)
            {
                if (IsKey(key, EnabledKey))
                {
                    if (bool.TryParse(value, out var enabled))
                        _enabled = enabled;
                    else
                        AddProblem($"'{EnabledKey}' must be true or false, but was '{value}'.");
                }
                else if (IsKey(key, DirectoryKey))
                {
                    _directory = value;
                }
                else if (IsKey(key, MaxFilesKey))
                {
                    if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxFiles) &&
                        maxFiles >= 1)
                        _maxFiles = maxFiles;
                    else
                        AddProblem($"'{MaxFilesKey}' must be a whole number of at least 1, but was '{value}'.");
                }
                else
                {
                    AddProblem($"Unknown setting '{key}'. " +
                               $"Expected {EnabledKey}, {DirectoryKey} or {MaxFilesKey}, " +
                               $"or log levels under [{LevelsSection}] or [{CategoriesSection}].");
                }
            }

            void ParseLevelsSetting(string key, string value)
            {
                if (IsKey(key, DefaultKey))
                {
                    if (TryParseLogLevel(key, value, out var logLevel))
                        _defaultLogLevel = logLevel;
                }
                else if (IsKey(key, GlobalKey))
                {
                    if (TryParseLogLevel(key, value, out var logLevel))
                        _globalLogLevel = logLevel;
                }
                else if (IsKey(key, UncategorizedKey))
                {
                    if (TryParseLogLevel(key, value, out var logLevel))
                        _uncategorizedLogLevel = logLevel;
                }
                else
                {
                    AddProblem($"Unknown setting '{key}' in [{LevelsSection}]. " +
                               $"Expected {DefaultKey}, {GlobalKey} or {UncategorizedKey}; " +
                               $"put categories under [{CategoriesSection}].");
                }
            }

            void ParseCategorySetting(string key, string value)
            {
                if (TryParseLogLevel(key, value, out var logLevel))
                    _categories[key] = logLevel;
            }

            bool TryParseLogLevel(string key, string value, out LogLevel logLevel)
            {
                if (LogLevelParser.TryParse(value, out logLevel, out var error))
                    return true;

                AddProblem($"'{key}': {error}");
                return false;
            }

            void AddProblem(string problem) => _problems.Add($"Line {_lineNumber}: {problem}");

            static bool IsKey(string text, string key) => string.Equals(text, key, StringComparison.OrdinalIgnoreCase);
        }
    }
}
