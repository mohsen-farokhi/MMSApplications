namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToNeedToBeCorrection : StateChanged
{
    public ChangedToNeedToBeCorrection(long contractId) :
        base(contractId)
    { }
}
