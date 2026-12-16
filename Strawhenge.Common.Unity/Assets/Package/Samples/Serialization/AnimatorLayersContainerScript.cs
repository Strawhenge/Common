using System.Collections;
using System.Collections.Generic;
using Strawhenge.Common.Unity.Serialization;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    public class AnimatorLayersContainerScript : MonoBehaviour
    {
        [SerializeField] AnimatorLayerList _layers;

        [ContextMenu(nameof(PrintLayers))]
        public void PrintLayers()
        {
            foreach (var layer in _layers.LayerNames)
                Debug.Log(layer);
        }
    }
}