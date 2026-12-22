using Strawhenge.Common.Unity.Logging;
using UnityEngine;

namespace Development.Logging
{
    public static class Configuration
    {
        public const string GlobalSettingResource = "Global";
        public const string UncategorizedSettingResource = "Uncategorized";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize()
        {
            LoggingSetup.Configure(
                globalSettingResourcePath: GlobalSettingResource,
                uncategorizedSettingResourcePath: UncategorizedSettingResource,
                enableBuildFileLogs: true);
        }
    }
}