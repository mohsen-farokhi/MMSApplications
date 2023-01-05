using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.OutboxProcessor.Handlers;

public class ChangedToNeedToBeCorrectionHandler :
    IDomainEventHandler<ChangedToNeedToBeCorrection>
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

        await Task.CompletedTask;
    }
}
