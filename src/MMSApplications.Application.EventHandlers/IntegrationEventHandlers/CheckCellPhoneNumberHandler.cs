using Framework.Application;
using MassTransit;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Contracts;

namespace MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

public class CheckCellPhoneNumberHandler :
    IConsumer<ChangedToInitialConfirmation>
{
    private readonly ICommandBus _commandBus;

    public CheckCellPhoneNumberHandler(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }

    public async Task Consume
        (ConsumeContext<ChangedToInitialConfirmation> context)
    {
        await _commandBus.Dispatch(new VerifyCellPhoneNumber
            (context.Message.ContractId,
            context.Message.CellPhoneNumber,
            context.Message.NationalCode));
    }
}
