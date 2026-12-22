using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization.AnimatorLayers
{
    [Serializable]
    public class AnimatorLayerList : IAnimatorLayerList
    {
        internal static string AnimatorControllerFieldName => nameof(_animatorController);

        internal static string LayerNamesFieldName => nameof(_layerNames);

        [SerializeField] RuntimeAnimatorController _animatorController;
        [SerializeField] string[] _layerNames = Array.Empty<string>();

        public IReadOnlyList<string> LayerNames => _layerNames;
    }
}