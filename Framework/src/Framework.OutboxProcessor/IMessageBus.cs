namespace Framework.OutboxProcessor
{
    public interface IMessageBus
    {
        Task Publish(object eventToPublish);
    }
}
