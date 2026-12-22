using System.Collections.Generic;

namespace Strawhenge.Common.Unity.Serialization.AnimatorLayers
{
    public interface IAnimatorLayerList
    {
        IReadOnlyList<string> LayerNames { get; }
    }
}