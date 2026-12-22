using System;
using UnityEngine;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    [Serializable]
    public class TestInnerFields
    {
        [SerializeField] int _deep;
    }
}