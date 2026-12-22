using Development.Logging;
using Strawhenge.Common.Unity.Editor.Logging;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Development.Editor
{
    public class LoggingBuildProcessor : IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildReport report) =>
            LogFileTemplate.WriteIfMissing(
                report,
                excludedCategories: new[]
                {
                    Configuration.GlobalSettingResource,
                    Configuration.UncategorizedSettingResource
                });
    }
}