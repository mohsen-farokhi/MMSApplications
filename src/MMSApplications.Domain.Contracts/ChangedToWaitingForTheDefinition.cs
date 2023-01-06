namespace MMSApplications.Domain.Contracts;

public class ChangedToWaitingForTheDefinition : StateChanged
{
    public ChangedToWaitingForTheDefinition(long contractId) :
        base(contractId)
    { }
}
