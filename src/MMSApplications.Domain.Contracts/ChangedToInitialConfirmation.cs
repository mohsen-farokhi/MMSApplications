namespace MMSApplications.Domain.Contracts;

public class ChangedToInitialConfirmation : StateChanged
{
    public ChangedToInitialConfirmation(long contractId) :
        base(contractId)
    { }
}
