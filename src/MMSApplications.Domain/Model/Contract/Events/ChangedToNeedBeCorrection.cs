namespace MMSApplications.Domain.Model.Contract.Events;

internal class ChangedToNeedBeCorrection : StateChanged
{
    public ChangedToNeedBeCorrection(long contractId) : base(contractId)
    {
    }
}
