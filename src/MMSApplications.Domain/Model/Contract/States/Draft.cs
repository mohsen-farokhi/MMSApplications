using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// پیش نویس
/// </summary>
public class Draft : ContractState
{
    public override Result<bool, Error> CanChangeNeedToBeCorrect() => true;
    public override Result<bool, Error> CanChangeToInitialConfirmation(Contract contract)
    {
        if (contract.Shop.BusinessLicense is null)
            return Errors.General.ValueIsRequired("BusinessLicense");

        return true;
    }

}
