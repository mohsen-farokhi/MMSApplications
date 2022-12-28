using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMSApplications.Domain.Model.Contract.States;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

internal class ContractStateMapping :
    IEntityTypeConfiguration<ContractState>
{
    public void Configure
        (EntityTypeBuilder<ContractState> builder)
    {
        builder.ToTable(name: "ContractStates");

        builder.HasKey(p => p.Value);

        builder.Property(p => p.Value)
            .ValueGeneratedNever()
            .IsRequired(required: true);

        builder.Property(p => p.Name)
            .IsRequired(required: true)
            .HasMaxLength(maxLength: ContractState.MaxLength);

        builder.HasData(ContractState.Draft);
        builder.HasData(ContractState.NeedToBeCorrected);
        builder.HasData(ContractState.InitialConfirmation);
        builder.HasData(ContractState.WaitingForTheDefinition);
        builder.HasData(ContractState.Defined);
        builder.HasData(ContractState.SerialAssignment);
        builder.HasData(ContractState.Installed);
    }
}
