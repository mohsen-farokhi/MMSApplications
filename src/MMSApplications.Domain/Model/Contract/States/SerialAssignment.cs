using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

/// <summary>
/// تخصیص سریال شده
/// </summary>
public class SerialAssignment : ContractState
{
    public SerialAssignment() :
        base(SerialAssignment.Value, SerialAssignment.Name)
    {
    }
    public override Result<bool, Error> CanChangeToInstall() => true;
}
