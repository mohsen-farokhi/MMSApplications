namespace MMSApplications.Domain.Contracts;

public class ChangedToInstall : StateChanged
{
    public ChangedToInstall(long contractId) :
        base(contractId)
    { }
}
