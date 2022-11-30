using Framework.Domain;

namespace MMSApplications.Domain.Model.Terminal.Events;

public class TerminalHasChangedToNasbEvent : DomainEvent
{
    public TerminalHasChangedToNasbEvent(long terminalId)
    {
        TerminalId = terminalId;

    }

    public long TerminalId { get; private set; }

}