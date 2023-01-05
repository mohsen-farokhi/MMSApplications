namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToWaitingForTheDefinition : StateChanged
{
    public ChangedToWaitingForTheDefinition(long contractId) :
        base(contractId)
    { }
}
