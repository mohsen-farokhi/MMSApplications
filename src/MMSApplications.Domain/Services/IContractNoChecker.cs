using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Domain.Services;

public interface IContractNoChecker
{
    Task<bool> IsDuplicated(ContractNo contractNo);
}
