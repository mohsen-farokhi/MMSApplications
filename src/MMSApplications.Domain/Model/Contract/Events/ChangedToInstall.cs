namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToInstall : StateChanged
{
    public ChangedToInstall(long contractId) :
        base(contractId)
    { }
}
