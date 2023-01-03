using Framework.Application;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MMSApplications.Application.Contracts.IntegrationEvents;
using MMSApplications.OutboxProcessor.Framework;
using Newtonsoft.Json;

namespace MMSApplications.OutboxProcessor;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEventTypeResolver _typeResolver;
    private readonly IIntegrationEventBus _eventBus;
    private readonly MMSApplicationRepository _repository;

    public Worker
        (ILogger<Worker> logger,
        IEventTypeResolver typeResolver,
        IIntegrationEventBus eventBus,
        MMSApplicationRepository repository)
    {
        _logger = logger;
        _typeResolver = typeResolver;
        _eventBus = eventBus;
        _repository = repository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _typeResolver.AddTypesFromAssembly
            (typeof(ChangedToInitialConfirmationIntegrationEvent).Assembly);

        var events =
            await _repository.GetIntegrationEvents();

        foreach (var @event in events)
        {
            var type = _typeResolver.GetType(@event.Type);

            if (type != null)
            {
                var domainEvent = (JsonConvert.DeserializeObject(@event.Data, type));
                await _eventBus.Publish((dynamic)domainEvent);
                // TODO: change flag of event to read
            }
        }
    }
}
