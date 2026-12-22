using Strawhenge.Common.Unity.Serialization.AnimatorLayers;
using Strawhenge.Common.Unity.Serialization.SerializedSource;
using UnityEngine;

namespace Development.Serialization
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