using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// نیاز به تصحیح اطلاعات
/// </summary>
public class NeedToBeCorrected : ContractState
{
    public override Result<bool, Error> CanChangeToInitialConfirmation() => true;
}
