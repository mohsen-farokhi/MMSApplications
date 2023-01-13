using FluentResults;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// نیاز به تصحیح اطلاعات
/// </summary>
public class NeedToBeCorrected : ContractState
{
    public NeedToBeCorrected() : 
        base(NeedToBeCorrected.Value, NeedToBeCorrected.Name)
    {
    }
    public override Result<bool> CanChangeToInitialConfirmation() => true;
}
