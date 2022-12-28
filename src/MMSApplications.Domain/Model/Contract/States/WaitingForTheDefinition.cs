using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// منتظر تعریف ترمینال
/// </summary>
public class WaitingForTheDefinition : ContractState
{
    public WaitingForTheDefinition() :
        base(WaitingForTheDefinition.Value, WaitingForTheDefinition.Name)
    {
    }
    public override Result<bool, Error> CanChangeNeedToBeCorrect() => true;
    public override Result<bool, Error> CanChangeToDefinitionInSwitch() => true;
}
