using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// تعریف شده
/// </summary>
public class IsDefined : ContractState
{
    public override Result<bool, Error> CanChangeToSerialAssignment() => true;
}
