using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Terminal.States;

public class DefinedState : ContractState
{
    public override Result<bool, Error> CanChangeToTakhsis(Terminal terminal)
    {

        return true;
    }
}