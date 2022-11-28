using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// نیاز به تصحیح اطلاعات
/// </summary>
public class NeedToBeCorrected : ContractState
{
    public override Result CanChangeToInitialConfirmation(Contract contract)
    {
        if (contract.Shop.BusinessLicense is null)
            return Result.Failure("BusinessLicense is required");

        return Result.Success();
    }
}
