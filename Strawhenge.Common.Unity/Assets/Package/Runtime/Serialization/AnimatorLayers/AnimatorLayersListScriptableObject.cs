using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization.AnimatorLayers
{
    [CreateAssetMenu(menuName =  "Strawhenge/Common/Animator Layer List")]
    public class AnimatorLayersListScriptableObject : ScriptableObject, IAnimatorLayerList
    {
        [SerializeField, Flatten] AnimatorLayerList _animatorLayerList;

        public IReadOnlyList<string> LayerNames => _animatorLayerList.LayerNames;
    }
}