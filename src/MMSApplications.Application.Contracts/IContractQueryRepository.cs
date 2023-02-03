using Framework.Application.Paging;

namespace MMSApplications.Application.Contracts;

public interface IContractQueryRepository
{
    Task<PagingResult<ContractDto>> GetAll(GetAllContractRequestDto request);
}
