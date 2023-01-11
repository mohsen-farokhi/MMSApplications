using System.Linq;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using Framework.Persistence;

namespace MMSApplications.Infrastructure.Persistence;

public class ContractRepository : IContractRepository
{
    private readonly Repository<Contract, DatabaseContext> _repository;

    public ContractRepository(DatabaseContext dbContext)
    {
        _repository =
            new Repository<Contract, DatabaseContext>(dbContext);
    }

    public IUnitOfWork UnitOfWork => _repository.Context;

    public async Task InsertAsync(Contract contract) =>
        await _repository.AddAsync(contract);

    public async Task<Contract> GetByIdAsync(long id)
    {
        var contract = await _repository.DbSet
            .Where(c => c.Id == id)
            .Include(c => c.Shop)
            .FirstOrDefaultAsync();

        return contract;
    }

    public async Task<bool> HasContractNo(ContractNo contractNo)
    {
        var result = await _repository.DbSet.AsNoTracking().AnyAsync
            (c => c.ContractNo == contractNo);

        return result;
    }
}
