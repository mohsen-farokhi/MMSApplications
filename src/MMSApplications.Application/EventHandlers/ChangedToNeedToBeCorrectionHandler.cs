using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.Application.EventHandlers;

public class ChangedToNeedToBeCorrectionHandler :
    IEventHandler<ChangedToNeedToBeCorrection>
{
    private readonly ILogger<ChangedToInitialConfirmationHandler> _logger;

    public ChangedToNeedToBeCorrectionHandler
        (ILogger<ChangedToInitialConfirmationHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToNeedToBeCorrection @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Contract changed to need to be correction!");

        await Task.CompletedTask;
    }
}
