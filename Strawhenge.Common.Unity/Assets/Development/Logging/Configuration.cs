using Strawhenge.Common.Unity;
using UnityEngine;

namespace Development.Logging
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