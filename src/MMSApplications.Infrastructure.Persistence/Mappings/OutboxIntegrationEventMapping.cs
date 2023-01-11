using Framework.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

public class OutboxIntegrationEventMapping : IEntityTypeConfiguration<OutboxItem>
{
    public void Configure(EntityTypeBuilder<OutboxItem> builder)
    {
        builder.Property(c => c.Type)
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();
    }
}
