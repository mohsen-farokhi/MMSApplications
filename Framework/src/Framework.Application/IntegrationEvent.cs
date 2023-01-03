namespace Framework.Application;

public abstract class IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent() : this(Guid.NewGuid())
    {
        CreatedDate = DateTime.Now;
    }

    protected IntegrationEvent(Guid id)
    {
        Id = id;
        CreatedDate = DateTime.Now;
    }

    public Guid Id { get; }
    public DateTime CreatedDate { get; }
}