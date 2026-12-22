using System.Collections.Generic;
using System.Linq;
using Strawhenge.Common.Unity.Animation;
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

        /// <summary>
        /// Adds the parameters the controller is missing, with their default values. One it already has with another
        /// type is left as it is (changing it could break the controller's own transitions) and reported instead.
        /// </summary>
        public static ParameterSetupResult EnsureParameters(
            this AnimatorController animatorController,
            params AnimatorParameterDefinition[] parameters) =>
            animatorController.EnsureParameters((IEnumerable<AnimatorParameterDefinition>)parameters);

        /// <inheritdoc cref="EnsureParameters(AnimatorController, AnimatorParameterDefinition[])"/>
        public static ParameterSetupResult EnsureParameters(
            this AnimatorController animatorController,
            IEnumerable<AnimatorParameterDefinition> parameters)
        {
            var existing = animatorController.parameters;
            var added = new List<string>();
            var typeMismatches = new List<ParameterTypeMismatch>();

            foreach (var parameter in parameters)
            {
                var match = System.Array.Find(existing, x => x.name == parameter.Name);

                if (match == null)
                {
                    animatorController.AddParameter(parameter.Create());
                    added.Add(parameter.Name);
                }
                else if (match.type != parameter.Type)
                {
                    typeMismatches.Add(new ParameterTypeMismatch(parameter.Name, parameter.Type, match.type));
                }
            }

            return new ParameterSetupResult(added, typeMismatches);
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