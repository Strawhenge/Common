using Strawhenge.Common.Unity.Serialization;
using System.Linq;
using UnityEngine;

namespace Strawhenge.Common.Unity
{
    public class AnimatorLayersContainerScript : MonoBehaviour
    {
        [SerializeField] AnimatorLayerList _layers;

        [SerializeField] SerializedSource<
            IAnimatorLayerList,
            AnimatorLayerList,
            AnimatorLayersListScriptableObject> _source;

        [ContextMenu(nameof(PrintLayers))]
        public void PrintLayers()
        {
            Debug.Log(string.Join(", ", _layers.LayerNames));
        }

        [ContextMenu(nameof(PrintSourceLayers))]
        public void PrintSourceLayers()
        {
            Debug.Log(string.Join(", ", _source.GetValue().LayerNames));
        }
    }
}