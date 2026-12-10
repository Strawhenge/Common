using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity.Helpers
{
    public static class ComponentRefHelper
    {
        public static void EnsureHierarchyComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return;

            LogWarning($"'{fieldName}' not set - locating in hierarchy.", context, logger);

            component =
                context.GetComponentInChildren<T>() ??
                context.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return;

            LogError($"'{typeof(T).Name}' not found in hierarchy.", context, logger);
        }

        public static void EnsureRootHierarchyComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return;

            LogWarning($"'{fieldName}' not set - locating in root hierarchy.", context, logger);

            component =
                context.GetComponentInChildren<T>() ??
                context.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return;

            var root = context.transform.root.gameObject;
            component =
                root.GetComponentInChildren<T>() ??
                root.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return;

            LogError($"'{typeof(T).Name}' not found in hierarchy.", context, logger);
        }

        public static void EnsureSceneComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return;

            LogWarning($"'{fieldName}' not set - locating in scene.", context, logger);

            component =
                Object.FindObjectOfType<T>() ??
                Object.FindObjectOfType<T>(includeInactive: true);

            if (component != null)
                return;

            LogError($"'{typeof(T).Name}' not found in scene.", context, logger);
        }

        public static void EnsureCamera(
            ref UnityEngine.Camera camera,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
        {
            if (camera != null)
                return;

            LogWarning($"'{fieldName}' not set - locating in scene.", context, logger);

            camera =
                UnityEngine.Camera.main ??
                Object.FindObjectOfType<UnityEngine.Camera>() ??
                Object.FindObjectOfType<UnityEngine.Camera>(includeInactive: true);

            if (camera != null)
                return;

            LogError($"'{nameof(UnityEngine.Camera)}' not found in scene.", context, logger);
        }

        static void LogWarning(string message, MonoBehaviour context, ILogger logger = null)
        {
            if (logger == null)
                Debug.LogWarning(message, context);
            else
                logger.LogWarning(message);
        }

        static void LogError(string message, MonoBehaviour context, ILogger logger = null)
        {
            if (logger == null)
                Debug.LogError(message, context);
            else
                logger.LogError(message);
        }
    }
}