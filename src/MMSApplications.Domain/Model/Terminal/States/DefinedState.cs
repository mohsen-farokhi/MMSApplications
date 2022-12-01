using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Terminal.States;

public class DefinedState : TerminalState
{
    public override Result<bool, Error> CanChangeToTakhsis(Terminal terminal)
    {
        //check in application layer ==== check avalability of Device .... 
        return true;
    }
}