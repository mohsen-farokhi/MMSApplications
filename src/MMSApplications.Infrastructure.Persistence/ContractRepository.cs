using Microsoft.EntityFrameworkCore;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Infrastructure.Persistence;

public class ContractRepository : IContractRepository
{

    private readonly Repository<Contract> _repository;

    public ContractRepository(DatabaseContext dbContext)
    {
        _repository = new Repository<Contract>(dbContext);
    }

    public async Task Add(Contract contract) =>
        await _repository.AddAsync(contract);

    public async Task<Contract> Get(long id) =>
        await _repository.FindAsync(id);

    public async Task<bool> HasContractNo(ContractNo contractNo)
    {
        var result =
            await _repository.DbSet
            .AnyAsync(c => c.ContractNo == contractNo);

        return result;
    }
}
