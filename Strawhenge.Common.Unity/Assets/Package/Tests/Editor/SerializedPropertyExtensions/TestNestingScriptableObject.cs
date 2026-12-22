using UnityEngine;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    public class TestNestingScriptableObject : ScriptableObject
    {
        [SerializeField] TestNestedFields _nested;
        [SerializeField] float _after;
    }
}