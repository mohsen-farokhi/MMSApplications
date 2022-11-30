namespace MMSApplications.Domain.Model.Contract.Events;

internal class ChangedToSerialAssignment : StateChanged
{
    public ChangedToSerialAssignment(long contractId) : base(contractId)
    {
    }
}
