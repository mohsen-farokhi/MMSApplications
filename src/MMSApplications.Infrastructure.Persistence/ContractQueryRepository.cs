using Framework.Application.Paging;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Application.Contracts;
using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Infrastructure.Persistence;

public class ContractQueryRepository : IContractQueryRepository
{
    private readonly QueryRepository<Contract> _queryRepository;

    public ContractQueryRepository(QueryDatabaseContext queryDatabaseContext)
    {
        _queryRepository =
            new QueryRepository<Contract>(queryDatabaseContext);
    }

    public async Task<PagingResult<ContractDto>> GetAll
        (GetAllContractRequestDto request)
    {
        var query = _queryRepository.DbSet.AsQueryable();

        if (string.IsNullOrWhiteSpace(request.ShopName) == false)
            query = query.Where
                (c => EF.Functions.Like(c.Shop.Name.Value, $"%{request.ShopName}%"));

        var result = new PagingResult<ContractDto>
        {
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            TotalCount =
                request.TotalCount != 0 ?
                request.TotalCount :
                await query.CountAsync(),
            Result = await query
                .OrderBy(string.Join(",", request.OrderBy))
                .Skip(request.PageSize * request.PageIndex)
                    .Take(request.PageSize)
                    .Select(c => new ContractDto
                    {
                        Id = c.Id,
                        ShopName = c.Shop.Name.Value,
                        BankId = c.AccountInfo.Bank.Value,
                        Iban = c.AccountInfo.Iban,
                        State = c.State.Value,
                    }).ToListAsync()
        };

        return result;
    }
}
