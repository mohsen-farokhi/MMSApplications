using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// منتظر تعریف ترمینال
/// </summary>
public class WaitingForTheDefinition : ContractState
{
    public override Result CanChangeNeedToBeCorrect() => Result.Success();
    public override Result CanChangeToIsDefined() => Result.Success();
}
