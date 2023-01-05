using Framework.Application;

namespace MMSApplications.Application.Contracts.IntegrationEvents;

public class ChangedToInitialConfirmationIntegrationEvent : IntegrationEvent
{
    public ChangedToInitialConfirmationIntegrationEvent
        (Guid id, long contractId) : base(id)
    {
        ContractId = contractId;
    }

    public long ContractId { get; private set; }
}
