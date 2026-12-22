using System;
using System.Collections.Generic;
using Strawhenge.Common.Unity.Animation;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    public static class ParameterIdHelper
    {
        /// <summary>
        /// Returns the highest value the supplied parameter is compared with anywhere in the animator, plus 1
        /// (1 when it isn't used).
        /// </summary>
        public static int Generate(AnimatorController animatorController, AnimatorParameter parameter) =>
            NextIds(UsedIds(animatorController, parameter))[0];

        /// <summary>
        /// Every value a transition compares the parameter with, in every layer and sub-state machine, from every
        /// kind of transition (from states, Any State, Entry and sub-state machines).
        /// </summary>
        public static IEnumerable<int> UsedIds(AnimatorController animatorController, AnimatorParameter parameter)
        {
            foreach (var transition in AnimatorControllerWalker.Transitions(animatorController))
            {
                foreach (var condition in transition.conditions)
                {
                    if (condition.parameter == parameter.Name)
                        yield return Mathf.RoundToInt(condition.threshold);
                }
            }
        }

        /// <summary>
        /// <paramref name="count"/> consecutive IDs, all above every used ID (from 1 when none are used).
        /// Concatenate any IDs used outside the controller (e.g. held by assets) with <see cref="UsedIds"/>.
        /// </summary>
        public static int[] NextIds(IEnumerable<int> usedIds, int count = 1)
        {
            if (count < 1)
                throw new ArgumentOutOfRangeException(nameof(count), count, "At least one ID is needed.");

            var highest = 0;
            foreach (var id in usedIds)
                highest = Math.Max(highest, id);

            var ids = new int[count];
            for (var i = 0; i < count; i++)
                ids[i] = highest + 1 + i;

            return ids;
        }
    }
}