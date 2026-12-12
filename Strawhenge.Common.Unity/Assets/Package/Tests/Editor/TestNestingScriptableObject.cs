using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class TestNestingScriptableObject : ScriptableObject
    {
        [SerializeField] TestNestedFields _nested;
        [SerializeField] float _after;
    }
}