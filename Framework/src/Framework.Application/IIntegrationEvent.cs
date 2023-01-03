namespace Framework.Application
{
    public interface IIntegrationEvent
    {
        DateTime CreatedDate { get; }
        Guid Id { get; }
    }
}