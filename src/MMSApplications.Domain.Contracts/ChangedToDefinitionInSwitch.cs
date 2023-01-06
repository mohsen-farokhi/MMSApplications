namespace MMSApplications.Domain.Contracts;

public class ChangedToDefinitionInSwitch : StateChanged
{
    public ChangedToDefinitionInSwitch(long contractId) :
        base(contractId)
    { }
}
