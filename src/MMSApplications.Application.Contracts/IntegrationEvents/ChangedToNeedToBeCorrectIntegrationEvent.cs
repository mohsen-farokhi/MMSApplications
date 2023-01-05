using Framework.Application;

namespace MMSApplications.Application.Contracts.IntegrationEvents
{
    public class ChangedToNeedToBeCorrectIntegrationEvent : IntegrationEvent
    {
        public ChangedToNeedToBeCorrectIntegrationEvent
            (Guid id, long contractId) : base(id)
        {
            ContractId = contractId;
        }

        public long ContractId { get; private set; }
    }
}
