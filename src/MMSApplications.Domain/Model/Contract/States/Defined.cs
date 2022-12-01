using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// تعریف شده
/// </summary>
public class Defined : ContractState
{
    public override Result<bool, Error> CanChangeToSerialAssignment() => true;
}
