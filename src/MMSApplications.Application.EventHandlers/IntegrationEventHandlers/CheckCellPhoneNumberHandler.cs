using Framework.Application;
using Framework.Core;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Contracts;
using MMSApplications.Domain.Services;

namespace MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

public class CheckCellPhoneNumberHandler :
    IIntegrationEventHandler<ChangedToInitialConfirmation>
{
    private readonly ICellPhoneNumberChecker _cellPhoneNumberChecker;
    private readonly ICommandBus _commandBus;

    public CheckCellPhoneNumberHandler
        (ICellPhoneNumberChecker cellPhoneNumberChecker,
        ICommandBus commandBus)
    {
        _cellPhoneNumberChecker = cellPhoneNumberChecker;
        _commandBus = commandBus;
    }

    public async Task Handle
        (ChangedToInitialConfirmation @event, CancellationToken cancellationToken)
    {
        var isVerified = await _cellPhoneNumberChecker.IsVerify
            (@event.CellPhoneNumber, @event.NationalCode);

        if (isVerified)
            await _commandBus.Dispatch
                (new VerifyCellPhoneNumber(@event.ContractId));
        //else
        //    await _commandBus.Dispatch(new ChangeToNeedToBeCorrection(@event.ContractId, reason));

        await Task.CompletedTask;
    }
}
