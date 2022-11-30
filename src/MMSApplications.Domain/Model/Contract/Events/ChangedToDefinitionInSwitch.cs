namespace MMSApplications.Domain.Model.Contract.Events;

internal class ChangedToDefinitionInSwitch : StateChanged
{
    public ChangedToDefinitionInSwitch(long contractId) : base(contractId)
    {
    }
}
