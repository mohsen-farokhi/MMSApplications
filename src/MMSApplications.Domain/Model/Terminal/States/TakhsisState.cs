using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Terminal.States;

public class TakhsisState : TerminalState
{
    public override Result<bool, Error> CanChangeToNasb(Terminal terminal)
    {
        return true;
    }
}