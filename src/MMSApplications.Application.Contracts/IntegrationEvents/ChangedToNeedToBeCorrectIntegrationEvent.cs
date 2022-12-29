using Framework.Application;

namespace MMSApplications.Application.Contracts.IntegrationEvents
{
    public class ChangedToNeedToBeCorrectIntegrationEvent : IntegrationEvent
    {
        public ChangedToNeedToBeCorrectIntegrationEvent
            (long contractId)
        {
            ContractId = contractId;
        }

        public long ContractId { get; private set; }
    }
}
