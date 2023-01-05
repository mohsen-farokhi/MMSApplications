using Framework.Application;
using MMSApplications.Application.Contracts.IntegrationEvents;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.Application.Services;

public interface IContractIntegrationEventMapper : IIntegrationEventMapper
{
}

public class ContractIntegrationEventMapper :
    IntegrationEventMapper, IContractIntegrationEventMapper
{
    protected override IntegrationEvent? MapDomainEvent<T>(T domainEvent)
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
