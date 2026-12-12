using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    [Serializable]
    public class TestInnerFields
    {
        [SerializeField] int _deep;
    }
}