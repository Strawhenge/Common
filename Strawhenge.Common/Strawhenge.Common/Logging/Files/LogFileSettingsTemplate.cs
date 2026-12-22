using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Strawhenge.Common.Logging.Files
{
    /// <summary>
    /// Creates the text of a log file settings file with logging off and every setting explained,
    /// listing the given categories so that whoever edits it can see the names available.
    /// </summary>
    public static class LogFileSettingsTemplate
    {
        public static string Create(IEnumerable<string> categories) =>
            Create(categories, Enumerable.Empty<string>());

        /// <param name="categories">Categories to list.</param>
        /// <param name="excludedCategories">Categories to leave out, ignoring case,
        /// such as the name of the settings asset used for uncategorized messages.</param>
        public static string Create(IEnumerable<string> categories, IEnumerable<string> excludedCategories)
        {
            if (categories == null)
                throw new ArgumentNullException(nameof(categories));

            if (excludedCategories == null)
                throw new ArgumentNullException(nameof(excludedCategories));

            var excluded = new HashSet<string>(
                excludedCategories
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Select(name => name.Trim()),
                StringComparer.OrdinalIgnoreCase);

            var names = categories
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Where(name => !excluded.Contains(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var text = new StringBuilder();

            text.AppendLine("# Logging settings. Set Enabled = true to write log files.");
            text.AppendLine("# Log levels are a comma separated list of Information, Warning, Error, or All / None.");
            text.AppendLine("# Comments must be on their own line, starting with # or ;.");
            text.AppendLine();
            text.AppendLine($"{LogFileSettingsParser.EnabledKey} = false");
            text.AppendLine();
            text.AppendLine("# Folder for log files, relative to the game's folder or absolute.");
            text.AppendLine("# Not set: a Logs folder in the game's persistent data folder.");
            text.AppendLine($"# {LogFileSettingsParser.DirectoryKey} = Logs");
            text.AppendLine();
            text.AppendLine("# Number of log files to keep, including the current run's.");
            text.AppendLine($"{LogFileSettingsParser.MaxFilesKey} = {LogFileSettings.DefaultMaxFiles}");
            text.AppendLine();
            text.AppendLine($"[{LogFileSettingsParser.LevelsSection}]");
            text.AppendLine("# For categories without their own line under [Categories], and Global if it isn't set.");
            text.AppendLine("# Not set: the levels set in the game.");
            text.AppendLine($"# {LogFileSettingsParser.DefaultKey} = Warning, Error");
            text.AppendLine();
            text.AppendLine("# For the global logger. Not set: Default, or the levels set in the game.");
            text.AppendLine($"# {LogFileSettingsParser.GlobalKey} = Warning, Error");
            text.AppendLine();
            text.AppendLine("# For messages without a category, such as direct Debug.Log calls. Not set: the levels set in the game.");
            text.AppendLine($"# {LogFileSettingsParser.UncategorizedKey} = Warning, Error");
            text.AppendLine();
            text.AppendLine($"[{LogFileSettingsParser.CategoriesSection}]");

            if (names.Length == 0)
                text.AppendLine("# No categories found. Add a line for each category: Name = All");

            foreach (var name in names)
            {
                if (CanBeKey(name))
                    text.AppendLine($"# {name} = All");
                else
                    text.AppendLine($"# '{name}' can't be set here, as its name contains '=' or starts with '[', '#' or ';'.");
            }

            return text.ToString();
        }

        static bool CanBeKey(string name) =>
            name.IndexOf('=') < 0 && !name.StartsWith("[") && !name.StartsWith("#") && !name.StartsWith(";");
    }
}
