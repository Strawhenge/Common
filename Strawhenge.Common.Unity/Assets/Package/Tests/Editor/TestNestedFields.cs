using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    [Serializable]
    public class TestNestedFields
    {
        [SerializeField] float _first;
        [SerializeField] TestInnerFields _inner;
        [HideInInspector, SerializeField] float _hidden;
        [SerializeField] int[] _values;
    }
}