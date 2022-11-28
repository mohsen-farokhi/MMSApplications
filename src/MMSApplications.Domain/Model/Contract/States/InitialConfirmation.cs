using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

public class InitialConfirmation : ContractState
{
    public override bool CanChangeNeedToBeCorrect(Contract contract) => true;

    public override Result CanChangeToInitialConfirmation(Contract contract)
    {
        if (contract.Shop.BusinessLicense is null)
            return Result.Failure("BusinessLicense is required");

        return Result.Success();
    }
}
