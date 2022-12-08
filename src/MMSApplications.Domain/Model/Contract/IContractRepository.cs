using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract;

public interface IContractRepository : IRepository
{
    Task<Contract> Get(long id);
    Task Add(Contract contract);
    Task<bool> HasContractNo(string contractNo);
}
