using System.Collections.Generic;

namespace Strawhenge.Common.Unity.Editor.Wizards.NestedFieldMigration
{
    class NestedFieldMigrationPlan
    {
        public NestedFieldMigrationPlan(IReadOnlyList<string> copiedFields, IReadOnlyList<string> unmatchedFields)
        {
            CopiedFields = copiedFields;
            UnmatchedFields = unmatchedFields;
        }

        // The nested object's fields that the asset has a field of the same name for.
        public IReadOnlyList<string> CopiedFields { get; }

        // The nested object's fields with no field of the same name on the asset, left as they are.
        public IReadOnlyList<string> UnmatchedFields { get; }
    }
}