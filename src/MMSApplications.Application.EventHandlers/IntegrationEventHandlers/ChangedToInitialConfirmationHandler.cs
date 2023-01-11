using Framework.Core;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Contracts;

namespace MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

public class ChangedToInitialConfirmationHandler :
    IIntegrationEventHandler<ChangedToInitialConfirmation>
{
    private readonly ILogger<ChangedToInitialConfirmation> _logger;

    public ChangedToInitialConfirmationHandler
        (ILogger<ChangedToInitialConfirmation> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToInitialConfirmation @event, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Contract changed to initial confirmation!");

        //TODO Dispatch Command

        await Task.CompletedTask;
    }
}
