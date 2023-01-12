using Framework.Application;

namespace MMSApplications.Application.Contracts;

public class VerifyCellPhoneNumber : ICommand
{
    public VerifyCellPhoneNumber
        (long contractId)
    {
        ContractId = contractId;
    }

    public long ContractId { get; set; }
}
