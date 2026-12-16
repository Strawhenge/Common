using System.Collections.Generic;

namespace Strawhenge.Common.Unity.Serialization
{
    public interface IAnimatorLayerList
    {
        IReadOnlyList<string> LayerNames { get; }
    }
}