using System.Collections.Generic;

namespace Strawhenge.Common.Logging.Files
{
    public class LogFileSettingsParseResult
    {
        public LogFileSettingsParseResult(LogFileSettings settings, IReadOnlyList<string> problems)
        {
            Settings = settings;
            Problems = problems;
        }

        public LogFileSettings Settings { get; }

        /// <summary>
        /// Problems found while parsing, each starting with its line number. Settings with problems keep their defaults.
        /// </summary>
        public IReadOnlyList<string> Problems { get; }
    }
}
