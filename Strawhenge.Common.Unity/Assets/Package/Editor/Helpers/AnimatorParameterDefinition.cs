using Strawhenge.Common.Unity.Animation;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    /// <summary>
    /// A parameter a controller needs, with its type and default value. Pass a package's list of these to
    /// <see cref="AnimatorControllerExtensions.EnsureParameters(UnityEditor.Animations.AnimatorController, AnimatorParameterDefinition[])"/>.
    /// </summary>
    public sealed class AnimatorParameterDefinition
    {
        AnimatorParameterDefinition(
            AnimatorParameter parameter,
            AnimatorControllerParameterType type,
            float defaultFloat = 0f,
            int defaultInt = 0,
            bool defaultBool = false)
        {
            Name = parameter.Name;
            Type = type;
            DefaultFloat = defaultFloat;
            DefaultInt = defaultInt;
            DefaultBool = defaultBool;
        }

        public static AnimatorParameterDefinition Float(AnimatorParameter parameter, float defaultValue = 0f) =>
            new(parameter, AnimatorControllerParameterType.Float, defaultFloat: defaultValue);

        public static AnimatorParameterDefinition Int(AnimatorParameter parameter, int defaultValue = 0) =>
            new(parameter, AnimatorControllerParameterType.Int, defaultInt: defaultValue);

        public static AnimatorParameterDefinition Bool(AnimatorParameter parameter, bool defaultValue = false) =>
            new(parameter, AnimatorControllerParameterType.Bool, defaultBool: defaultValue);

        public static AnimatorParameterDefinition Trigger(AnimatorParameter parameter) =>
            new(parameter, AnimatorControllerParameterType.Trigger);

        public string Name { get; }

        public AnimatorControllerParameterType Type { get; }

        /// <summary>Only used for floats.</summary>
        public float DefaultFloat { get; }

        /// <summary>Only used for ints.</summary>
        public int DefaultInt { get; }

        /// <summary>Only used for bools.</summary>
        public bool DefaultBool { get; }

        /// <summary>A new controller parameter with this name, type and default value.</summary>
        public AnimatorControllerParameter Create() => new()
        {
            name = Name,
            type = Type,
            defaultFloat = DefaultFloat,
            defaultInt = DefaultInt,
            defaultBool = DefaultBool
        };
    }
}