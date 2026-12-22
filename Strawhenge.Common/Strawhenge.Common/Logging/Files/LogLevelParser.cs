
namespace Strawhenge.Common.Logging.Files
{
    public static class LogLevelParser
    {
        /// <summary>
        /// Parses a comma separated list of log levels, e.g. "Warning, Error", "All" or "None".
        /// Names are case insensitive. Numbers are not accepted.
        /// </summary>
        public static bool TryParse(string text, out LogLevel logLevel, out string error)
        {
            logLevel = LogLevel.None;
            error = null;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "No log levels given. Use 'None' to turn logging off.";
                return false;
            }

            var result = LogLevel.None;

            foreach (var part in text.Split(','))
            {
                var name = part.Trim();

                if (!TryParseName(name, out var level))
                {
                    error = $"'{name}' is not a log level. " +
                            "Expected a comma separated list of Information, Warning, Error, or All / None.";
                    return false;
                }

                result |= level;
            }

            logLevel = result;
            return true;
        }

        static bool TryParseName(string name, out LogLevel level)
        {
            switch (name.ToLowerInvariant())
            {
                case "none":
                    level = LogLevel.None;
                    return true;
                case "information":
                    level = LogLevel.Information;
                    return true;
                case "warning":
                    level = LogLevel.Warning;
                    return true;
                case "error":
                    level = LogLevel.Error;
                    return true;
                case "all":
                    level = LogLevel.All;
                    return true;
                default:
                    level = LogLevel.None;
                    return false;
            }
        }
    }
}
