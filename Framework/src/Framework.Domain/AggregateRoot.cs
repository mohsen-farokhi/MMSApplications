using CSharpFunctionalExtensions;

namespace Framework.Domain;

public abstract class AggregateRoot<TKey> : 
    Entity<TKey>, IAggregateRoot
{
    private List<DomainEvent> _domainEvents = new();

    public IReadOnlyCollection<DomainEvent> GetDomainEvents() => _domainEvents;

    protected void Causes(DomainEvent @event)
    {
        _domainEvents.Add(@event);
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
