using CSharpFunctionalExtensions;
using Framework.Core;

namespace Framework.Domain;

public abstract class AggregateRoot<TKey> : 
    Entity<TKey>, IAggregateRoot
{
    private List<IEvent> _domainEvents = new();

    public IReadOnlyCollection<IEvent> GetDomainEvents() => _domainEvents;

    protected void Causes(IEvent @event)
    {
        _domainEvents.Add(@event);
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
