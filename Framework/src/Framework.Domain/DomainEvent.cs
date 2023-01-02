using Framework.Core;

namespace Framework.Domain
{
    public abstract record DomainEvent : IEvent
    {
        public DateTime CreatedDate => DateTime.Now;
        public Guid EventId => Guid.NewGuid();
    }
}