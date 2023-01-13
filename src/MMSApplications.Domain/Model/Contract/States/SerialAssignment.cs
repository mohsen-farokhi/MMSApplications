using FluentResults;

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
    public override Result<bool> CanChangeToInstall() => true;
}
