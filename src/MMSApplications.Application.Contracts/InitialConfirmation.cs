using Framework.Application;

namespace MMSApplications.Application.Contracts;

public class InitialConfirmation : ICommand
{
    public InitialConfirmation(long contractId)
    {
        ContractId = contractId;
    }

    public long ContractId { get; set; }
}
