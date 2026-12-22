using UnityEngine;

namespace Strawhenge.Common.Unity.AnimatorBehaviours
{
    /// <summary>
    /// Lets a StateMachineBehaviour find a component on its Animator's GameObject, through the Animator each
    /// callback is given, instead of being subscribed to from outside.
    /// </summary>
    /// <remarks>
    /// Unity creates new behaviour instances whenever it rebuilds the Animator (turned off and on, GameObject
    /// deactivated, controller swapped), so nothing outside should hold on to them. Each instance belongs to one
    /// Animator, so it can cache what it finds; new instances start empty and look again.
    /// Hold one per behaviour instance: <c>readonly AnimatorComponentCache&lt;MyScript&gt; _script = new();</c>
    /// </remarks>
    /// <typeparam name="T">The component to find on the Animator's GameObject.</typeparam>
    public sealed class AnimatorComponentCache<T> where T : Component
    {
        T _component;

        /// <summary>
        /// Gets the component from the Animator's GameObject. Looks again while nothing is cached,
        /// or the cached component was destroyed.
        /// </summary>
        public bool TryGet(Animator animator, out T component)
        {
            if (_component == null)
                animator.TryGetComponent(out _component);

            component = _component;
            return _component != null;
        }
    }
}