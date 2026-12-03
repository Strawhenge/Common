using UnityEditor.Animations;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    // Animator controllers built in memory. Destroy them in the test's tear-down.
    static class TestControllers
    {
        // One layer with no states.
        public static AnimatorController Empty()
        {
            var controller = new AnimatorController { name = "Test Controller" };
            controller.AddLayer("Base Layer");
            return controller;
        }

        // A layer synced to the first one, so it has no state machine of its own.
        public static void AddSyncedLayer(AnimatorController controller)
        {
            controller.AddLayer(new AnimatorControllerLayer
            {
                name = "Synced",
                defaultWeight = 1,
                syncedLayerIndex = 0
            });
        }
    }
}