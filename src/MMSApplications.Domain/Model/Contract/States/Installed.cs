namespace MMSApplications.Domain.Model.Contract.States;
/// <summary>
/// نصب شده
/// </summary>
public class Installed : ContractState
{
    public Installed() : base(Installed.Value, Installed.Name)
    {
    }
}
