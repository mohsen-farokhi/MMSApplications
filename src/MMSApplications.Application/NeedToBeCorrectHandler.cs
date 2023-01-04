using Framework.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Application;

public class NeedToBeCorrectHandler :
    ICommandHandler<NeedToBeCorrect>
{
    private readonly IContractRepository _contractRepository;

    public NeedToBeCorrectHandler
        (IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task Handle(NeedToBeCorrect command)
    {
        var foundContract =
            await _contractRepository.GetByIdAsync(command.ContractId);

        var result = foundContract.NeedToBeCorrect();

        if (result.IsSuccess)
            await _contractRepository.UnitOfWork.CommitAsync();
    }
}
