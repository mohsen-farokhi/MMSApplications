using Framework.Core;

namespace MMSApplications.Application.EventHandlers.Parties;

public class PartyDefined : IEvent
{
    public DateTime CreatedDate { get; }
    public Guid EventId { get; }
    public string Name { get; set; }
    public long PartyId { get; set; }
    public long? ParentPartyId { get; set; }
}