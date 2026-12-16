using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization
{
    [Serializable]
    public class AnimatorLayerList
    {
        [SerializeField] RuntimeAnimatorController _animatorController;
        [SerializeField] string[] _layerNames;
        
        public IReadOnlyList<string> LayerNames => _layerNames;
    }
}