using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.OutboxProcessor.Handlers;

public class ChangedToInitialConfirmationHandler :
    IDomainEventHandler<ChangedToInitialConfirmation>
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

        await Task.CompletedTask;
    }
}
