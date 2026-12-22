using System;
using System.Linq;
using System.Reflection;
using FunctionalUtilities;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    /// <summary>
    /// Draws a read-only "Private Fields" foldout in a custom inspector, listing a target's private instance fields
    /// and their current values. Useful for watching a class's state in play mode.
    /// </summary>
    /// <remarks>
    /// Fields marked [SerializeField] are left out, as the default inspector already shows them.
    /// Only fields declared on <typeparamref name="TTarget"/> itself are listed, not those of its base classes.
    /// Values only refresh when the inspector repaints, so call Repaint() regularly (e.g. from EditorApplication.update)
    /// to watch them change.
    /// </remarks>
    public class PrivateFieldInspector<TTarget> where TTarget : class
    {
        readonly Func<ValueMaybe<TTarget>> _getTarget;
        readonly FieldInfo[] _fields;

        public PrivateFieldInspector(TTarget target) : this(() => target)
        {
        }
      
        public PrivateFieldInspector(Func<ValueMaybe<TTarget>> getTarget)
        {
            _getTarget = getTarget;
            _fields = typeof(TTarget)
                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(field => !field.IsDefined(typeof(SerializeField), inherit: false))
                .ToArray();
        }

        public bool IsShowing { get; private set; }

        public void Inspect()
        {
            IsShowing = EditorGUILayout.Foldout(IsShowing, "Private Fields");

            if (!IsShowing)
                return;

            if (!_getTarget().HasSome(out var target))
            {
                EditorGUILayout.LabelField($"{typeof(TTarget).Name} not available.");
                return;
            }

            EditorGUI.BeginDisabledGroup(true);

            foreach (var field in _fields)
                EditorGUILayout.TextField(field.Name, field.GetValue(target)?.ToString());

            EditorGUI.EndDisabledGroup();
        }
    }
}