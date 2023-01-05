namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToInitialConfirmation : StateChanged
{
    public ChangedToInitialConfirmation(long contractId) :
        base(contractId)
    { }
}
