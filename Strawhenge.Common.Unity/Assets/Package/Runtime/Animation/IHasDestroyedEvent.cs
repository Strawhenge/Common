using System;

namespace Strawhenge.Common.Unity.AnimatorBehaviours
{
    [Obsolete]
    public interface IHasDestroyedEvent
    {
        event Action Destroyed;
    }
}