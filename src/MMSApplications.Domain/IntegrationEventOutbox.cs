using CSharpFunctionalExtensions;

namespace MMSApplications.Domain;

public class IntegrationEventOutbox : Entity<Guid>
{
    public IntegrationEventOutbox(Guid id, string type, string data)
    {
        Id = id;
        Type = type;
        Data = data;
    }

    public string Type { get; private set; }

    public string Data { get; private set; }

    public bool IsRead { get; private set; }

    public void Read()
    {
        IsRead = true;
    }
}
