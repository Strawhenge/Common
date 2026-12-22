using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Strawhenge.Common.Logging.Files;
using Strawhenge.Common.Unity.Logging;
using UnityEditor;
using UnityEditor.Build.Reporting;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity.Editor.Logging
{
    /// <summary>
    /// Writes a logging.ini template next to a build, where <see cref="LoggingSetup"/> reads it.
    /// The template has logging off and lists the categories of every <see cref="LogSettingsScriptableObject"/>
    /// in the project. Global and Uncategorized are set under [Levels], so exclude their settings assets' names.
    /// An existing logging.ini is never overwritten.
    /// What it did is logged with <see cref="GlobalUnityLogger"/>.
    /// </summary>
    /// <example>
    /// // In an Editor folder.
    /// class LoggingBuildProcessor : IPostprocessBuildWithReport
    /// {
    ///     public int callbackOrder => 0;
    ///
    ///     public void OnPostprocessBuild(BuildReport report) =>
    ///         LogFileTemplate.WriteIfMissing(report, excludedCategories: new[] { "Global", "Uncategorized" });
    /// }
    /// </example>
    public static class LogFileTemplate
    {
        /// <summary>
        /// Writes the template for a Windows, Linux or macOS build. Other platforms are skipped.
        /// </summary>
        /// <param name="report">The build's report.</param>
        /// <param name="excludedCategories">Categories to leave out of the template, ignoring case,
        /// such as the name of the settings asset used for uncategorized messages.</param>
        public static void WriteIfMissing(BuildReport report, params string[] excludedCategories)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            var platform = report.summary.platform;
            var logger = GlobalUnityLogger.Instance;

            if (!TryGetGameDirectory(platform, report.summary.outputPath, out var gameDirectory))
            {
                logger.LogInformation($"{LoggingSetup.ConfigFileName} not written: {platform} builds don't read it.");
                return;
            }

            WriteIfMissing(gameDirectory, excludedCategories, logger);
        }

        /// <summary>
        /// Writes the template to <paramref name="gameDirectory"/>: the folder containing the executable
        /// on Windows and Linux, or the .app bundle on macOS.
        /// </summary>
        /// <param name="gameDirectory">The folder to write logging.ini to.</param>
        /// <param name="excludedCategories">Categories to leave out of the template, ignoring case,
        /// such as the name of the settings asset used for uncategorized messages.</param>
        public static void WriteIfMissing(string gameDirectory, params string[] excludedCategories) =>
            WriteIfMissing(gameDirectory, excludedCategories, GlobalUnityLogger.Instance);

        /// <summary>
        /// As <see cref="WriteIfMissing(string, string[])"/>, logging to <paramref name="logger"/>.
        /// Lets tests send messages to their own output instead of the Console.
        /// </summary>
        internal static void WriteIfMissing(string gameDirectory, IEnumerable<string> excludedCategories, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(gameDirectory))
                throw new ArgumentException("A directory is required.", nameof(gameDirectory));

            if (excludedCategories == null)
                throw new ArgumentNullException(nameof(excludedCategories));

            if (logger == null)
                throw new ArgumentNullException(nameof(logger));

            var path = Path.Combine(gameDirectory, LoggingSetup.ConfigFileName);

            if (File.Exists(path))
            {
                logger.LogInformation($"{LoggingSetup.ConfigFileName} already exists, so it was left unchanged: '{path}'.");
                return;
            }

            if (!Directory.Exists(gameDirectory))
            {
                logger.LogWarning($"{LoggingSetup.ConfigFileName} not written: '{gameDirectory}' doesn't exist.");
                return;
            }

            File.WriteAllText(path, LogFileSettingsTemplate.Create(FindCategories(), excludedCategories));
            logger.LogInformation($"Wrote {LoggingSetup.ConfigFileName} template: '{path}'.");
        }

        /// <summary>
        /// Where <see cref="LoggingSetup"/> looks for logging.ini: the parent of Application.dataPath.
        /// That's the executable's folder on Windows and Linux, and the .app bundle on macOS.
        /// </summary>
        internal static bool TryGetGameDirectory(BuildTarget platform, string outputPath, out string gameDirectory)
        {
            gameDirectory = null;

            if (string.IsNullOrWhiteSpace(outputPath))
                return false;

            switch (platform)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                case BuildTarget.StandaloneLinux64:
                    // The output path is the executable.
                    gameDirectory = Path.GetDirectoryName(outputPath);
                    return !string.IsNullOrEmpty(gameDirectory);

                case BuildTarget.StandaloneOSX:
                    // The output path is the .app bundle.
                    gameDirectory = outputPath;
                    return true;

                default:
                    return false;
            }
        }

        static string[] FindCategories() =>
            AssetDatabase.FindAssets($"t:{nameof(LogSettingsScriptableObject)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<LogSettingsScriptableObject>)
                .Where(settings => settings != null)
                .Select(settings => settings.Category)
                .ToArray();
    }
}
