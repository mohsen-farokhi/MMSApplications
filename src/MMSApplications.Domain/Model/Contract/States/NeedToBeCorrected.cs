using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// نیاز به تصحیح اطلاعات
/// </summary>
public class NeedToBeCorrected : ContractState
{
    public override Result<bool, Error> CanChangeToInitialConfirmation(Contract contract)
    {
        if (contract.Shop.BusinessLicense is null)
            return Errors.General.ValueIsRequired("BusinessLicense");

        return true;
    }
}
