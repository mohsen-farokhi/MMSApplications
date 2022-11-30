using Framework.Domain;

namespace MMSApplications.Domain.Model.Terminal.Events;

public class TerminalHasChangedToJamAavaryEvent : DomainEvent
{
    public TerminalHasChangedToJamAavaryEvent(long terminalId)
    {
        TerminalId = terminalId;

    }
    public long TerminalId { get; private set; }

}