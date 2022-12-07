using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMSApplications.Domain.Model.Contract;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

public class ContractMapping : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {

    }
}
