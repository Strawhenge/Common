using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    [Serializable]
    public class MigrationTestNestedFields
    {
        public const float NestedOnlyDefault = 7f;

        [SerializeField] float _speed;
        [SerializeField] int[] _values;
        [SerializeField] MigrationTestReferencedScriptableObject _reference;
        [SerializeField] MigrationTestInnerFields _inner;
        [SerializeField] float _nestedOnly = NestedOnlyDefault;

        public float Speed => _speed;

        public int[] Values => _values;

        public MigrationTestReferencedScriptableObject Reference => _reference;

        public MigrationTestInnerFields Inner => _inner;

        public float NestedOnly => _nestedOnly;
    }
}