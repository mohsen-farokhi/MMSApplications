namespace Framework.Domain
{
    public interface IAggregateRoot
    {
        IReadOnlyList<IDomainEvent> GetChanges();
        void ClearChanges();
    }
}