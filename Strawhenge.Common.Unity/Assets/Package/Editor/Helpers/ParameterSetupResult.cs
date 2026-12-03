using System.Collections.Generic;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    /// <summary>
    /// What <see cref="AnimatorControllerExtensions.EnsureParameters(UnityEditor.Animations.AnimatorController, AnimatorParameterDefinition[])"/> did.
    /// </summary>
    public sealed class ParameterSetupResult
    {
        internal ParameterSetupResult(IReadOnlyList<string> added, IReadOnlyList<ParameterTypeMismatch> typeMismatches)
        {
            Added = added;
            TypeMismatches = typeMismatches;
        }

        /// <summary>The names of the parameters it added.</summary>
        public IReadOnlyList<string> Added { get; }

        /// <summary>Parameters the controller already had with another type, left as they were.</summary>
        public IReadOnlyList<ParameterTypeMismatch> TypeMismatches { get; }
    }
}