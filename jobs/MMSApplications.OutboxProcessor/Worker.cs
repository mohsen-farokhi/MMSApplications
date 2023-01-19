using Framework.OutboxProcessor;
using MassTransit;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Contracts;
using Newtonsoft.Json;

namespace MMSApplications.OutboxProcessor;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEventTypeResolver _typeResolver;
    private readonly SqlDataStore _repository;
    private readonly IMessageBus _bus;

    public Worker
        (ILogger<Worker> logger,
        IEventTypeResolver typeResolver,
        SqlDataStore repository,
        IMessageBus bus)
    {
        _logger = logger;
        _typeResolver = typeResolver;
        _repository = repository;
        _bus = bus;
    }

    protected override async Task ExecuteAsync
        (CancellationToken stoppingToken)
    {
        _typeResolver.AddTypesFromAssembly
            (typeof(ChangedToInitialConfirmation).Assembly);

        while (!stoppingToken.IsCancellationRequested)
        {
            var events =
                await _repository.GetIntegrationEvents();

            foreach (var outboxItem in events.Chunk(10))
            {
                foreach (var @event in outboxItem)
                {
                    _logger.LogInformation($"Event Appeared : {@event.Type}");

                    var type = _typeResolver.GetType(@event.Type);

                    if (type != null)
                    {
                        var domainEvent =
                            (JsonConvert.DeserializeObject(@event.Data, type));

                        await _bus.Publish((dynamic)domainEvent);
                    }
                    else
                        _logger.LogWarning($"type '{@event.Type}' not found !");
                }

                await _repository.MarkAllAsRead
                    (outboxItem.Select(c => c.Id));
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
