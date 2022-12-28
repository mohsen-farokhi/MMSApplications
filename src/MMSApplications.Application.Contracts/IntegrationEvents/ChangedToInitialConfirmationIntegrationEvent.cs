using Framework.Application;

namespace MMSApplications.Application.Contracts.IntegrationEvents;

public class ChangedToInitialConfirmationIntegrationEvent : IntegrationEvent
{
    public ChangedToInitialConfirmationIntegrationEvent
        (long contractId)
    {
        ContractId = contractId;
    }

    public long ContractId { get; private set; }
}
