using Strawhenge.Common.Updateables;

namespace Strawhenge.Common.Tests.Updateables
{
    class UpdateableStub<T> : Updateable<T>
    {
        public UpdateableStub(T value) : base(value)
        {
        }

        public void Set(T value) => Update(value);
    }
}
