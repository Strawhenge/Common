using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    [Serializable]
    public class MigrationTestInnerFields
    {
        [SerializeField] int _count;

        public MigrationTestInnerFields()
        {
        }

        public MigrationTestInnerFields(int count)
        {
            _count = count;
        }

        public int Count => _count;
    }
}