using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Application.Contracts.IntegrationEvents;

namespace MMSApplications.OutboxProcessor.Handlers;

public class ChangedToInitialConfirmationHandler :
    IIntegrationEventHandler<ChangedToInitialConfirmationIntegrationEvent>
{
    private readonly ILogger<ChangedToInitialConfirmationHandler> _logger;

    public ChangedToInitialConfirmationHandler
        (ILogger<ChangedToInitialConfirmationHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToInitialConfirmationIntegrationEvent @event)
    {
        _logger.LogInformation("Contract changed to initial confirmation!");

        await Task.CompletedTask;
    }
}
