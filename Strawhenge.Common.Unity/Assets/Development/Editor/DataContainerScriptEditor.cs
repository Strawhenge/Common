using System;
using System.Text;
using Development.Serialization;
using UnityEditor;
using UnityEngine;

namespace Development.Editor
{
    [CustomEditor(typeof(DataContainerScript))]
    public class DataContainerScriptEditor : UnityEditor.Editor
    {
        DataContainerScript _target;

        void OnEnable()
        {
            _target = target as DataContainerScript;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.Separator();

            GUILayout.Label("Data");
            DisplayData(_target.Data);

            GUILayout.Label("Flattened Data");
            DisplayData(_target.FlattenedData);
        }

        void DisplayData(IData data)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"{nameof(IData.Id)}: {data.Id.ToString()}");
            sb.AppendLine($"{nameof(IData.Name)}: {data.Name}");
            sb.AppendLine($"{nameof(IData.IsValid)}: {data.IsValid}");
            sb.AppendLine($"{nameof(IData.Range)}: {data.Range}");
            sb.AppendLine($"{nameof(IData.Destination)}: {data.Destination}");

            EditorGUILayout.HelpBox(sb.ToString(), MessageType.Info);
        }
    }
}