using FluentResults;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// پیش نویس
/// </summary>
public class Draft : ContractState
{
    public Draft() : base(Draft.Value, Draft.Name)
    {
    }

    public override Result<bool> CanChangeNeedToBeCorrect() => true;
    public override Result<bool> CanChangeToInitialConfirmation() => true;
}
