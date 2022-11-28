namespace Framework.Core
{
    public interface IEvent
    {
        public DateTime PublishDateTime { get; }
        public Guid EventId { get; }
    }
}
