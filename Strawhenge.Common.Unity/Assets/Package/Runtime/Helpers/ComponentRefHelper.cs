using UnityEngine;
using ILogger = Strawhenge.Common.Logging.ILogger;

namespace Strawhenge.Common.Unity.Helpers
{
    public static class ComponentRefHelper
    {
        public static bool EnsureHierarchyComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return true;

            LogWarning($"'{fieldName}' not set - locating in hierarchy.", context, logger);

            component = context.GetComponentInChildren<T>();

            if (component == null)
                component = context.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return true;

            LogError($"'{typeof(T).Name}' not found in hierarchy.", context, logger);
            return false;
        }

        public static bool EnsureRootHierarchyComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return true;

            LogWarning($"'{fieldName}' not set - locating in root hierarchy.", context, logger);

            component = context.GetComponentInChildren<T>();

            if (component == null)
                component = context.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return true;

            var root = context.transform.root.gameObject;
            component = root.GetComponentInChildren<T>();
            if (component == null)
                component = root.GetComponentInChildren<T>(includeInactive: true);

            if (component != null)
                return true;

            LogError($"'{typeof(T).Name}' not found in hierarchy.", context, logger);
            return false;
        }

        public static bool EnsureHierarchyOrParentComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return true;

            LogWarning($"'{fieldName}' not set - locating in hierarchy and parents.", context, logger);

            component = context.GetComponentInChildren<T>();

            if (component == null)
                component = context.GetComponentInChildren<T>(includeInactive: true);

            if (component == null)
            {
                for (var parent = context.transform.parent; parent != null; parent = parent.parent)
                {
                    if (parent.TryGetComponent(out component))
                        break;
                }
            }

            if (component != null)
                return true;

            LogError($"'{typeof(T).Name}' not found in hierarchy or parents.", context, logger);
            return false;
        }

        public static bool EnsureSceneComponent<T>(
            ref T component,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
            where T : Component
        {
            if (component != null)
                return true;

            LogWarning($"'{fieldName}' not set - locating in scene.", context, logger);

            component = Object.FindObjectOfType<T>();

            if (component == null)
                component = Object.FindObjectOfType<T>(includeInactive: true);

            if (component != null)
                return true;

            LogError($"'{typeof(T).Name}' not found in scene.", context, logger);
            return false;
        }

        public static bool EnsureCamera(
            ref UnityEngine.Camera camera,
            string fieldName,
            MonoBehaviour context,
            ILogger logger = null)
        {
            if (camera != null)
                return true;

            LogWarning($"'{fieldName}' not set - locating in scene.", context, logger);

            camera = UnityEngine.Camera.main;

            if (camera == null)
                camera = Object.FindObjectOfType<UnityEngine.Camera>();

            if (camera == null)
                camera = Object.FindObjectOfType<UnityEngine.Camera>(includeInactive: true);

            if (camera != null)
                return true;

            LogError($"'{nameof(UnityEngine.Camera)}' not found in scene.", context, logger);
            return false;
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