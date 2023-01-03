using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Application.Contracts.IntegrationEvents;

namespace MMSApplications.Application.EventHandlers;

public class ChangedToNeedToBeCorrectionHandler :
    IIntegrationEventHandler<ChangedToNeedToBeCorrectIntegrationEvent>
{
    private readonly ILogger<ChangedToNeedToBeCorrectionHandler> _logger;

    public ChangedToNeedToBeCorrectionHandler
        (ILogger<ChangedToNeedToBeCorrectionHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToNeedToBeCorrectIntegrationEvent @event)
    {
        _logger.LogInformation("Contract changed to need to be correction!");

        await Task.CompletedTask;
    }
}
