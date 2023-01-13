using Framework.Domain;

namespace Framework.Persistence;

public class OutboxItem : AggregateRoot<Guid>
{
    public OutboxItem
        (Guid id, string type, string data)
    {
        Id = id;
        Type = type;
        Data = data;
    }

    private OutboxItem()
    {
    }

    public string Type { get; private set; }

    public string Data { get; private set; }

    public DateTime PublishDateTime { get; private set; } = DateTime.Now;

    public bool IsRead { get; private set; }

    public void Read() => IsRead = true;
}
