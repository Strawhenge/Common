using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    // The old fields (all but _settings), and the nested object they're migrated into. The rest aren't nestable.
    public class MigrationTestScriptableObject : ScriptableObject
    {
        // ReSharper disable NotAccessedField.Local
        // These are all used by the tests via Unity's reflection'.
        [SerializeField] float _speed;
        [SerializeField] int[] _values;
        [SerializeField] MigrationTestReferencedScriptableObject _reference;
        [SerializeField] MigrationTestInnerFields _inner;
        [SerializeField] float _assetOnly;
        [SerializeField] MigrationTestNestedFields _settings;
        [SerializeField] MigrationTestReferencedScriptableObject _unityObject;
        [SerializeField] MigrationTestNestedFields[] _nestedArray;
        [NonSerialized] public MigrationTestNestedFields NotSerialized;
        // ReSharper restore NotAccessedField.Local

        public float Speed => _speed;

        public float AssetOnly => _assetOnly;

        public MigrationTestNestedFields Settings => _settings;

        public void SetFields(
            float speed,
            int[] values,
            MigrationTestReferencedScriptableObject reference,
            MigrationTestInnerFields inner,
            float assetOnly)
        {
            _speed = speed;
            _values = values;
            _reference = reference;
            _inner = inner;
            _assetOnly = assetOnly;
        }

        public void ClearSettings() => _settings = null;
    }
}