using UnityEngine;

namespace Strawhenge.Common.Unity.Events
{
    public abstract class EventScriptableObject : ScriptableObject
    {
        public abstract void Invoke(GameObject gameObject);
    }
}
