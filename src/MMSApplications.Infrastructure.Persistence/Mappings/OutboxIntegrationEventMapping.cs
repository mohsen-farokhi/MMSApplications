using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

public class OutboxIntegrationEventMapping : IEntityTypeConfiguration<OutboxIntegrationEvent>
{
    public void Configure(EntityTypeBuilder<OutboxIntegrationEvent> builder)
    {
        builder.Property(c => c.Type)
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();
    }
}
