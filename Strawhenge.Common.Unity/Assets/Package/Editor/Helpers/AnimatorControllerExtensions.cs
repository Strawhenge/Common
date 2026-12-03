using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    public static class AnimatorControllerExtensions
    {
        public static void EnsureParametersExist(
            this AnimatorController animatorController,
            params (AnimatorParameter, AnimatorControllerParameterType)[] parameters)
        {
            foreach (var (parameter, parameterType) in parameters)
            {
                if (animatorController.parameters.All(p => p.name != parameter.Name))
                    animatorController.AddParameter(parameter.Name, parameterType);
            }
        }

        public static AnimatorControllerLayer CreateLayer(
            this AnimatorController animatorController,
            string layerName,
            AvatarMask avatarMask = null)
        {
            var layer = new AnimatorControllerLayer
            {
                name = layerName,
                defaultWeight = 1,
                avatarMask = avatarMask,
                stateMachine = new AnimatorStateMachine()
            };

            animatorController.AddLayer(layer);

            AssetDatabase.AddObjectToAsset(layer.stateMachine, AssetDatabase.GetAssetPath(animatorController));

            return layer;
        }

        /// <summary>
        /// The layers with a <typeparamref name="TBehaviour"/> on any of their state machines (the root, or a
        /// sub-state machine however deep), or on any of their states. Synced layers have no state machine of their
        /// own, so they're never included.
        /// </summary>
        public static IReadOnlyList<AnimatorControllerLayer> GetLayersContaining<TBehaviour>(
            this AnimatorController animatorController)
            where TBehaviour : StateMachineBehaviour
        {
            return animatorController.layers
                .Where(layer => layer.stateMachine != null && Contains(layer.stateMachine))
                .ToArray();

            static bool Contains(AnimatorStateMachine root) =>
                AnimatorControllerWalker.StateMachines(root)
                    .Any(stateMachine => stateMachine.behaviours.OfType<TBehaviour>().Any()) ||
                AnimatorControllerWalker.States(root)
                    .Any(state => state.behaviours.OfType<TBehaviour>().Any());
        }
    }
}