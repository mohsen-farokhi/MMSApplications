namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToDefinitionInSwitch : StateChanged
{
    public ChangedToDefinitionInSwitch(long contractId) : base(contractId)
    {
    }
}
