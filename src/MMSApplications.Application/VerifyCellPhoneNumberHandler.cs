using FluentResults;
using Framework.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Services;

namespace MMSApplications.Application;

public class VerifyCellPhoneNumberHandler :
    ICommandHandler<VerifyCellPhoneNumber>
{
    private readonly IContractRepository _contractRepository;
    private readonly ICellPhoneNumberChecker _cellPhoneNumberChecker;

    public VerifyCellPhoneNumberHandler
        (IContractRepository contractRepository,
        ICellPhoneNumberChecker cellPhoneNumberChecker)
    {
        _contractRepository = contractRepository;
        _cellPhoneNumberChecker = cellPhoneNumberChecker;
    }
    public async Task<Result> Handle(VerifyCellPhoneNumber command)
    {
        var isVerify = await _cellPhoneNumberChecker.IsVerify
            (command.CellPhoneNumber, command.NationalCode);

        if (isVerify)
        {

            var foundContract = await _contractRepository.GetByIdAsync
                (command.ContractId);

            foundContract.Shop.ContactInfo.VerifyCellPhoneNumber();

            await _contractRepository.UnitOfWork.SaveChangesAsync();
        }
        else
        {
            // TODO: Set reason of not verified
        }

        return Result.Ok()
            .WithSuccess(Resources.Messages.Successes.SuccessOperation);
    }
}
