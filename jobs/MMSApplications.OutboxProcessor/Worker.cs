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
    private readonly IBus _bus;

    public Worker
        (ILogger<Worker> logger,
        IEventTypeResolver typeResolver,
        SqlDataStore repository,
        IBus bus)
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

            foreach (var @event in events)
            {
                var type = _typeResolver.GetType(@event.Type);

                if (type != null)
                {
                    var domainEvent =
                        (JsonConvert.DeserializeObject(@event.Data, type));

                    await _bus.Publish((dynamic)domainEvent);

                    await _repository.Read(@event.Id);
                }
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}
