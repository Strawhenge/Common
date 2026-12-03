using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    /// <summary>
    /// A parameter the controller has, but with another type than the one needed.
    /// </summary>
    public sealed class ParameterTypeMismatch
    {
        internal ParameterTypeMismatch(
            string name,
            AnimatorControllerParameterType expectedType,
            AnimatorControllerParameterType actualType)
        {
            Name = name;
            ExpectedType = expectedType;
            ActualType = actualType;
        }

        public string Name { get; }

        public AnimatorControllerParameterType ExpectedType { get; }

        public AnimatorControllerParameterType ActualType { get; }

        public override string ToString() =>
            $"Parameter '{Name}' is {ActualType}, but needs to be {ExpectedType}.";
    }
}