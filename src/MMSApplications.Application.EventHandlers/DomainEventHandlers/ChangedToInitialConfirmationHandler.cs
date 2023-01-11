using Framework.Core;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Contracts;

namespace MMSApplications.Application.EventHandlers.DomainEventHandlers;

public class ChangedToInitialConfirmationHandler :
    IDomainEventHandler<ChangedToInitialConfirmation>
{
    private readonly ILogger<ChangedToInitialConfirmationHandler> _logger;

    public ChangedToInitialConfirmationHandler
        (ILogger<ChangedToInitialConfirmationHandler> logger)
    {
        _logger = logger;
    }

    public async Task Handle
        (ChangedToInitialConfirmation @event, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Contract changed to initial confirmation!");

        await Task.CompletedTask;
    }
}
