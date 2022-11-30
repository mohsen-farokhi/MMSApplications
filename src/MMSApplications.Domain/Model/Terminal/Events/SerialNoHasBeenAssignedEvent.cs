using Framework.Domain;

namespace MMSApplications.Domain.Model.Terminal.Events;

public class SerialNoHasBeenAssignedEvent : DomainEvent
{
    public SerialNoHasBeenAssignedEvent(long terminalId, string serialNo)
    {
        TerminalId = terminalId;
        SerialNo = serialNo;
    }

    public long TerminalId { get; private set; }
    public string SerialNo { get; private set; }

}