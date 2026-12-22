using UnityEngine;

namespace Strawhenge.Common.Unity
{
    static class Configuration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Initialize()
        {
            LoggingSetup.Configure(
                globalSettingResourcePath: "ScriptableObjects/Global",
                uncategorizedSettingResourcePath: "ScriptableObjects/Uncategorized",
                enableBuildFileLogs: true);
        }
    }
}