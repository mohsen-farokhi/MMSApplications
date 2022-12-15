using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Services;

public class ContractNoChecker : IContractNoChecker
{
    private readonly IContractRepository _contractRepository;

    public ContractNoChecker(IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task<bool> IsDuplicated(ContractNo contractNo) =>
        await _contractRepository.HasContractNo(contractNo);
}
