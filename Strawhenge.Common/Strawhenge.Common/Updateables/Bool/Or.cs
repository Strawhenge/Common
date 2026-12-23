using System.Collections.Generic;
using System.Linq;

namespace Strawhenge.Common.Updateables.Bool
{
    sealed class Or : Updateable<bool>
    {
        readonly List<Updateable<bool>> _updateables = new List<Updateable<bool>>();

        public Or(IEnumerable<Updateable<bool>> updateables) : this(updateables.ToArray())
        {
        }

        // Private secondary constructor with array, to avoid multiple enumerations.
        Or(Updateable<bool>[] updateables) : base(updateables.Any(x => x.Current))
        {
            Add(updateables);
        }

        internal void Add(IEnumerable<Updateable<bool>> updateables)
        {
            foreach (var updateable in updateables)
            {
                _updateables.Add(updateable);
                updateable.Changed += _ => Recalculate();
            }

            // Once all are added, so that Changed is raised at most once.
            Recalculate();
        }

        void Recalculate() => Update(_updateables.Any(x => x.Current));
    }
}
