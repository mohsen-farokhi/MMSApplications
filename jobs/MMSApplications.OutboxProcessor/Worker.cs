using Framework.Application;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MMSApplications.Application.Contracts.IntegrationEvents;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.OutboxProcessor.Framework;
using Newtonsoft.Json;

namespace MMSApplications.OutboxProcessor;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEventTypeResolver _typeResolver;
    private readonly IIntegrationEventBus _eventBus;
    private readonly MMSApplicationRepository _repository;
    private readonly IContractIntegrationEventMapper _mapper;

    public Worker
        (ILogger<Worker> logger,
        IEventTypeResolver typeResolver,
        IIntegrationEventBus eventBus,
        MMSApplicationRepository repository,
        IContractIntegrationEventMapper mapper)
    {
        _logger = logger;
        _typeResolver = typeResolver;
        _eventBus = eventBus;
        _repository = repository;
        _mapper = mapper;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _typeResolver.AddTypesFromAssembly
            (typeof(ChangedToInitialConfirmation).Assembly);

        var events =
            await _repository.GetIntegrationEvents();

        foreach (var @event in events)
        {
            var type = _typeResolver.GetType(@event.Type);

            if (type != null)
            {
                var domainEvent =
                    (JsonConvert.DeserializeObject(@event.Data, type));

                var integrationEvent =
                    _mapper.MapDomainEvent((dynamic)domainEvent);

                if (integrationEvent != null)
                    await _eventBus.Publish(integrationEvent);

                // TODO: change flag of event to read
            }
        }
    }
}
