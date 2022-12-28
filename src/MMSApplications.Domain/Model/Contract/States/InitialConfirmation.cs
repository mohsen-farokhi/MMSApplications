using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// در انتظار تایید بازاریابی
/// </summary>
public class InitialConfirmation : ContractState
{
    public InitialConfirmation() : 
        base(InitialConfirmation.Value, InitialConfirmation.Name)
    {
    }
    public override Result<bool, Error> CanChangeNeedToBeCorrect() => true;
    public override Result<bool, Error> CanChangeToWaitingForTheDefinition() => true;
}
