namespace Framework.Domain
{
    public interface IAggregateRoot
    {
        IReadOnlyCollection<DomainEvent> GetDomainEvents();
        void ClearDomainEvents();
    }
}