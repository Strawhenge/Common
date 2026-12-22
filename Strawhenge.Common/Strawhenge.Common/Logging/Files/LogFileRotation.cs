using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Strawhenge.Common.Logging.Files
{
    /// <summary>
    /// Chooses a new timestamped log file for each run, e.g. "log_2026-12-22_14-06-01.txt",
    /// and deletes the oldest log files so that at most a set number are kept.
    /// </summary>
    public static class LogFileRotation
    {
        const string TimestampFormat = "yyyy-MM-dd_HH-mm-ss";

        static readonly Regex LogFileName = new Regex(
            @"^log_\d{4}-\d{2}-\d{2}_\d{2}-\d{2}-\d{2}(_\d+)?\.txt$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        /// <summary>
        /// Creates the directory if needed, deletes the oldest log files to leave room for the new one,
        /// and returns the new file's path. The file itself is not created.
        /// Only files named like this class's log files are ever deleted; a file that can't be deleted is left alone.
        /// </summary>
        /// <exception cref="IOException">The directory can't be created.</exception>
        /// <exception cref="UnauthorizedAccessException">The directory can't be created.</exception>
        public static string PrepareNewFile(string directory, int maxFiles, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("A directory is required.", nameof(directory));

            if (maxFiles < 1)
                throw new ArgumentOutOfRangeException(nameof(maxFiles), maxFiles, "Must be at least 1.");

            Directory.CreateDirectory(directory);

            var path = GetUnusedPath(directory, now);
            DeleteOldest(directory, keep: maxFiles - 1);
            return path;
        }

        static string GetUnusedPath(string directory, DateTime now)
        {
            var name = "log_" + now.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            var path = Path.Combine(directory, name + ".txt");

            for (var suffix = 2; File.Exists(path); suffix++)
                path = Path.Combine(directory, $"{name}_{suffix}.txt");

            return path;
        }

        static void DeleteOldest(string directory, int keep)
        {
            var oldest = Directory.GetFiles(directory, "log_*.txt")
                .Where(path => LogFileName.IsMatch(Path.GetFileName(path)))
                .OrderByDescending(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                .Skip(keep);

            foreach (var path in oldest)
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }
    }
}
