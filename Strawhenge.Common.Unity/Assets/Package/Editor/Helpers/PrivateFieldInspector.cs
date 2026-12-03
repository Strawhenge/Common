using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    /// <summary>
    /// Draws a read-only "Private Fields" foldout in a custom inspector, listing a target's private instance fields
    /// and their current values. Useful for watching a plain C# controller's state in play mode.
    /// </summary>
    /// <remarks>
    /// Fields marked [SerializeField] are left out, as the default inspector already shows them.
    /// Only fields declared on <typeparamref name="TTarget"/> itself are listed, not those of its base classes.
    /// Values only refresh when the inspector repaints, so call Repaint() regularly (e.g. from EditorApplication.update)
    /// to watch them change.
    /// </remarks>
    public class PrivateFieldInspector<TTarget> where TTarget : class
    {
        readonly Func<TTarget> _getTarget;
        readonly FieldInfo[] _fields;
        bool _show;

        public PrivateFieldInspector(TTarget target) : this(() => target)
        {
        }

        /// <summary>
        /// For a target that may not exist yet (e.g. created in play mode): read each time it's drawn.
        /// Return null when there's nothing to show.
        /// </summary>
        public PrivateFieldInspector(Func<TTarget> getTarget)
        {
            _getTarget = getTarget;
            _fields = typeof(TTarget)
                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(field => !field.IsDefined(typeof(SerializeField), inherit: false))
                .ToArray();
        }

        public bool IsShowing => _show;

        public void Inspect()
        {
            _show = EditorGUILayout.Foldout(_show, "Private Fields");

            if (!_show)
                return;

            var target = _getTarget();

            if (target == null)
            {
                EditorGUILayout.LabelField("Shown in play mode.");
                return;
            }

            EditorGUI.BeginDisabledGroup(true);

            foreach (var field in _fields)
                EditorGUILayout.TextField(field.Name, field.GetValue(target)?.ToString());

            EditorGUI.EndDisabledGroup();
        }
    }
}