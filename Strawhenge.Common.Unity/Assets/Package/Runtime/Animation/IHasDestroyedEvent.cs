using System;

namespace Strawhenge.Common.Unity.Animation
{
    [Obsolete]
    public interface IHasDestroyedEvent
    {
        event Action Destroyed;
    }
}