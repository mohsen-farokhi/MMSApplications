using Framework.Application;
using Microsoft.Extensions.Logging;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.Application.EventHandlers;

public class ChangedToInitialConfirmationHandler : 
    IEventHandler<ChangedToInitialConfirmation>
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
