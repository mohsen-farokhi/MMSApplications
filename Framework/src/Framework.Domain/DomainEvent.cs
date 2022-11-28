namespace Framework.Domain
{
    public abstract class DomainEvent : IDomainEvent
    {
        protected DomainEvent()
        {
            PublishDateTime = DateTime.Now;
            EventId = Guid.NewGuid();
        }

        public DateTime PublishDateTime { get; private set; }
        public Guid EventId { get; private set; }
    }
}