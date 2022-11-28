using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// پیش نویس
/// </summary>
public class Draft : ContractState
{
    public override Result CanChangeNeedToBeCorrect() => Result.Success();
    public override Result CanChangeToInitialConfirmation(Contract contract)
    {
        if (contract.Shop.BusinessLicense is null)
            return Result.Failure("BusinessLicense is required");

        return Result.Success();
    }

}
