using Framework.Application;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.Application.Contracts.IntegrationEvents;

public interface IContractIntegrationEventMapper : IIntegrationEventMapper
{
    IntegrationEvent? MapDomainEvent<T>(T domainEvent);
}

public class ContractIntegrationEventMapper :
    IntegrationEventMapper, IContractIntegrationEventMapper
{
    public IntegrationEvent? MapDomainEvent<T>(T domainEvent)
    {
        return domainEvent switch
        {
            ChangedToInitialConfirmation @event =>
                new ChangedToInitialConfirmationIntegrationEvent(@event.EventId, @event.ContractId),

            ChangedToNeedToBeCorrection @event =>
                new ChangedToNeedToBeCorrectIntegrationEvent(@event.EventId, @event.ContractId),

            { } => null
        };
    }
}
