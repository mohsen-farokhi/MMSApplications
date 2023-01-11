using Framework.Core;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Contracts;

namespace MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

public class ChangedToNeedToBeCorrectionHandler :
    IIntegrationEventHandler<ChangedToNeedToBeCorrection>
{
    private readonly ILogger<ChangedToNeedToBeCorrection> _logger;

    public ChangedToNeedToBeCorrectionHandler
        (ILogger<ChangedToNeedToBeCorrection> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToNeedToBeCorrection @event, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Contract changed to need to be correction!");

        //TODO Dispatch Command

        await Task.CompletedTask;
    }
}
