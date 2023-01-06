namespace MMSApplications.Domain.Contracts;

public class ChangedToNeedToBeCorrection : StateChanged
{
    public ChangedToNeedToBeCorrection(long contractId) :
        base(contractId)
    { }
}
