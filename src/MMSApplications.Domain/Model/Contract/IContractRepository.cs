using Framework.Persistence;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public interface IContractRepository : IRepository<Contract>
{
    Task<Contract> GetByIdAsync(long id);
    Task InsertAsync(Contract contract);
    Task<bool> HasContractNo(ContractNo contractNo);
}
