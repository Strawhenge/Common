using Strawhenge.Common.Unity.Animation;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    public static class AnimatorConditions
    {
        /// <summary>
        /// Whether the transition has a condition on the parameter with the mode.
        /// </summary>
        public static bool Has(AnimatorTransitionBase transition, AnimatorParameter parameter, AnimatorConditionMode mode)
        {
            foreach (var condition in transition.conditions)
            {
                if (condition.parameter == parameter.Name && condition.mode == mode)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// The ID the transition is for: the value it needs the ID parameter to equal.
        /// </summary>
        public static bool TryGetId(AnimatorTransitionBase transition, AnimatorParameter idParameter, out int id)
        {
            foreach (var condition in transition.conditions)
            {
                if (condition.parameter == idParameter.Name && condition.mode == AnimatorConditionMode.Equals)
                {
                    id = Mathf.RoundToInt(condition.threshold);
                    return true;
                }
            }

            id = 0;
            return false;
        }
    }
}