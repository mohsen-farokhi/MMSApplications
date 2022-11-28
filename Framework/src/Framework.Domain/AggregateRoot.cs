using CSharpFunctionalExtensions;

namespace Framework.Domain
{
    public abstract class AggregateRoot<TKey> : Entity<TKey>, IAggregateRoot
    {
        private List<IDomainEvent> _changes = new List<IDomainEvent>();
        protected void Causes(IDomainEvent @event)
        {
            _changes.Add(@event);
        }
        public IReadOnlyList<IDomainEvent> GetChanges() => _changes;
        public void ClearChanges()
        {
            _changes.Clear();
        }
    }
}
 