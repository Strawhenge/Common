using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization
{
    [Serializable]
    public class AnimatorLayerList
    {
        [SerializeField] RuntimeAnimatorController _animatorController;
        [SerializeField] int[] _layerIds;
        
        public IReadOnlyList<int> LayerIds => _layerIds;
    }
}