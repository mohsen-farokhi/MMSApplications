using Framework.Domain;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public interface IContractRepository : IRepository
{
    Task<Contract> Get(long id);
    Task Add(Contract contract);
    Task<bool> HasContractNo(ContractNo contractNo);
}
