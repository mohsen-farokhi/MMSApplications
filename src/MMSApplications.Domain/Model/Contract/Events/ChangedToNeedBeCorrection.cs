namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToNeedBeCorrection : StateChanged
{
    public ChangedToNeedBeCorrection(long contractId) :
        base(contractId)
    {
    }
}
