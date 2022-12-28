using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMSApplications.Domain.Model.Contract.ValueObjects;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

internal class BankMapping :
    IEntityTypeConfiguration<Bank>
{
    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable(name: "Banks");

        builder.HasKey(p => p.Value);

        builder.Property(p => p.Value)
            .ValueGeneratedNever()
            .IsRequired(required: true);

        builder.Property(p => p.Name)
            .IsRequired(required: true)
            .HasMaxLength(maxLength: Bank.MaxLength);

        builder.HasData(Bank.Ayandeh);
        builder.HasData(Bank.Meli);
        builder.HasData(Bank.Parsian);
        builder.HasData(Bank.Mellat);
        builder.HasData(Bank.Saman);
    }
}
