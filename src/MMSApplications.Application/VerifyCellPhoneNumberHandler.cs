using FluentResults;
using Framework.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Application;

public class VerifyCellPhoneNumberHandler :
    ICommandHandler<VerifyCellPhoneNumber>
{
    private readonly IContractRepository _contractRepository;

    public VerifyCellPhoneNumberHandler
        (IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }
    public async Task<Result> Handle(VerifyCellPhoneNumber command)
    {
        var foundContract = await _contractRepository.GetByIdAsync
            (command.ContractId);

        foundContract.Shop.ContactInfo.VerifyCellPhoneNumber();

        await _contractRepository.UnitOfWork.SaveChangesAsync();

        return Result.Ok();
    }
}
