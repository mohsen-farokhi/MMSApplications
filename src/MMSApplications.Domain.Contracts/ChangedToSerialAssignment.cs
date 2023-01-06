namespace MMSApplications.Domain.Contracts;

public class ChangedToSerialAssignment : StateChanged
{
    public ChangedToSerialAssignment(long contractId) :
        base(contractId)
    { }
}
