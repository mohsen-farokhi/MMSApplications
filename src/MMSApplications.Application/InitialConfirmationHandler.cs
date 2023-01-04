using Framework.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Application;

public class InitialConfirmationHandler :
    ICommandHandler<InitialConfirmation>
{
    private readonly IContractRepository _contractRepository;

    public InitialConfirmationHandler
        (IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task Handle(InitialConfirmation command)
    {
        var foundContract =
            await _contractRepository.GetByIdAsync(command.ContractId);

        var result = foundContract.InitialConfirmation();

        if (result.IsSuccess)
            await _contractRepository.UnitOfWork.CommitAsync();
    }
}
