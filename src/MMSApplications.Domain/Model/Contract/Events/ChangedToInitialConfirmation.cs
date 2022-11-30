namespace MMSApplications.Domain.Model.Contract.Events;

internal class ChangedToInitialConfirmation : StateChanged
{
    public ChangedToInitialConfirmation(long contractId) : base(contractId)
    {
    }
}
