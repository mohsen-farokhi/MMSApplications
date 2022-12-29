using Framework.Application;

namespace MMSApplications.Application.Contracts;

public class NeedToBeCorrect : ICommand
{
    public NeedToBeCorrect(long contractId)
    {
        ContractId = contractId;
    }

    public long ContractId { get; set; }
}
