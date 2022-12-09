using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Infrastructure.Persistence;

public class ContractRepository : IContractRepository
{
    public Task Add(Contract contract)
    {
        throw new NotImplementedException();
    }

    public Task<Contract> Get(long id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> HasContractNo(string contractNo)
    {
        throw new NotImplementedException();
    }
}
