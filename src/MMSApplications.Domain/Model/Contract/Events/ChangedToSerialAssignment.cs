namespace MMSApplications.Domain.Model.Contract.Events;

public class ChangedToSerialAssignment : StateChanged
{
    public ChangedToSerialAssignment(long contractId) :
        base(contractId)
    { }
}
