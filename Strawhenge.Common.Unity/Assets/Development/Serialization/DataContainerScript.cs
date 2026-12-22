using Strawhenge.Common.Unity.Serialization.SerializedSource;
using UnityEngine;

namespace Development.Serialization
{
    public class DataContainerScript : MonoBehaviour
    {
        [SerializeField] SerializedSource<IData, SerializedData, DataScriptableObject> _data;
        [SerializeField] SerializedSource<IData, SerializedData, FlattenedDataScriptableObject> _flattenedData;

        public IData Data => _data.GetValue();

        public IData FlattenedData => _flattenedData.GetValue();
    }
}