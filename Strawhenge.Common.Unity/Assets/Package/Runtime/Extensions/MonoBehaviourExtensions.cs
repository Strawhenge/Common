using System;
using System.Collections;
using FunctionalUtilities;
using UnityEngine;

namespace Strawhenge.Common.Unity.Extensions
{
    public static class MonoBehaviourExtensions
    {
        public static Maybe<Coroutine> InvokeAsSoonAs(
            this MonoBehaviour monoBehaviour,
            Func<bool> condition,
            Action action)
        {
            if (condition())
            {
                action();
                return Maybe.None<Coroutine>();
            }

            return monoBehaviour.StartCoroutine(WaitUntilConditionMetCoroutine());

            IEnumerator WaitUntilConditionMetCoroutine()
            {
                yield return new WaitUntil(condition);
                action();
            }
        }
    }
}