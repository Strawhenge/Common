using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.AnimatorBehaviours
{
    public static class AnimatorExtensions
    {
        [Obsolete]
        public static StateMachineEvents<T> AddEvents<T>(this Animator animator, Action<T> subscribe,
            Action<T> unsubscribe) where T : StateMachineBehaviour, IHasDestroyedEvent =>
            new(animator, subscribe, unsubscribe);
    }
}