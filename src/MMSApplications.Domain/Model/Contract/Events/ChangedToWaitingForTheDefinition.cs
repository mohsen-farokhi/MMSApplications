namespace MMSApplications.Domain.Model.Contract.Events
{
    internal class ChangedToWaitingForTheDefinition : StateChanged
    {
        public ChangedToWaitingForTheDefinition(long contractId) : base(contractId)
        {
        }
    }
}
