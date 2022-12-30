namespace Framework.Domain;

public class OutboxIntegrationEvent : AggregateRoot<Guid>
{
    public OutboxIntegrationEvent
        (string type, string data)
    {
        Id = Guid.NewGuid();
        Type = type;
        Data = data;
    }

    private OutboxIntegrationEvent()
    {
    }

    public string Type { get; private set; }

    public string Data { get; private set; }

    public DateTime CreatedDate { get; private set; } = DateTime.Now;

    public bool IsRead { get; private set; }

    public void Read() => IsRead = true;
}
