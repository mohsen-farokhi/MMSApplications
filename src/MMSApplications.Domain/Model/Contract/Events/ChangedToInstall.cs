namespace MMSApplications.Domain.Model.Contract.Events;

internal class ChangedToInstall : StateChanged
{
    public ChangedToInstall(long contractId) : base(contractId)
    {
    }
}
