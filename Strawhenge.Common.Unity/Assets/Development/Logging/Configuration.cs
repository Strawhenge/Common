using UnityEngine;

namespace Strawhenge.Common.Unity
{
    static class Configuration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize()
        {
            LoggingSetup.Configure(
                globalSettingResourcePath: "Global",
                uncategorizedSettingResourcePath: "Uncategorized",
                enableBuildFileLogs: true);
        }
    }
}