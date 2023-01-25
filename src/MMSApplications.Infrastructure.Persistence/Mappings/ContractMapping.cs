using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;
using Newtonsoft.Json;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

internal class ContractMapping : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.ToTable("Contracts");

        builder.Property(c => c.State)
            .HasConversion(c => c.Value, c => ContractStateFactory.GetByValue(c));

        builder.OwnsOne(c => c.AccountInfo, c =>
        {
            c.Property(a => a.Bank)
                .HasColumnName(nameof(Bank))
                .HasConversion(c => c.Value, c => Enumeration.FromValue<Bank>(c));

            c.Property(a => a.Iban)
                .HasColumnName(nameof(AccountInfo.Iban))
                .HasMaxLength(AccountInfo.MaxLength)
                .IsRequired()
                .IsUnicode();
        });

        builder.HasOne(c => c.Shop)
                .WithOne(s => s.Contract)
                .HasForeignKey<Shop>(s => s.ContractId);

        builder.Property(c => c.ContractNo)
            .HasColumnName(nameof(Contract.ContractNo))
            .HasMaxLength(ContractNo.MaxLength)
            .IsUnicode(false)
            .IsRequired()
            .HasConversion(c => c.Value, c => ContractNo.Create(c).Value);

        builder.Ignore(c => c.Merchant);

        builder.OwnsOne<MerchantContainer>("_merchant", c =>
        {
            c.ToTable("Merchants");

            c.WithOwner().HasForeignKey("ContractId");

            c.Property<Name>("_firstName")
                .HasColumnName(nameof(Merchant.FirstName))
                .HasMaxLength(Name.MaxLength)
                .IsRequired()
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<Name>("_lastName")
                .HasColumnName(nameof(Merchant.LastName))
                .HasMaxLength(Name.MaxLength)
                .IsRequired()
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<Name?>("_enFirstName")
                .HasColumnName(nameof(Merchant.EnFirstName))
                .HasMaxLength(Name.MaxLength)
                .IsUnicode(false)
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<Name?>("_enLastName")
                .HasColumnName(nameof(Merchant.EnLastName))
                .HasMaxLength(Name.MaxLength)
                .IsUnicode(false)
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<NationalCode>("_nationalCode")
                .HasColumnName(nameof(Merchant.NationalCode))
                .HasMaxLength(NationalCode.FixLength)
                .IsUnicode(false)
                .IsRequired()
                .HasConversion(c => c.Value, c => NationalCode.Create(c).Value);

            c.Property<Name?>("_fatherName")
                .HasColumnName(nameof(Merchant.FatherName))
                .HasMaxLength(Name.MaxLength)
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<Name?>("_enFatherName")
                .HasColumnName(nameof(Merchant.EnFatherName))
                .HasMaxLength(Name.MaxLength)
                .IsUnicode(false)
                .HasConversion(c => c.Value, c => Name.Create(c).Value);

            c.Property<DateTime?>("_birthDate")
                .HasColumnName(nameof(Merchant.BirthDate))
                .HasColumnType("date");

            c.Property<string?>("_corporationNationalId")
                .HasColumnName(nameof(LegalMerchant.CorporationNationalId))
                .HasMaxLength(LegalMerchant.CorporationNationalIdMaxLength)
                .IsUnicode(false);

            c.Property<string?>("_registrationNumber")
                .HasColumnName(nameof(LegalMerchant.RegistrationNumber))
                .HasMaxLength(LegalMerchant.RegistrationNumberMaxLength)
                .IsUnicode(false);

            c.Property<DateTime?>("_registrationDate")
                .HasColumnName(nameof(LegalMerchant.RegistrationDate))
                .HasColumnType("date");

            c.Property<string?>("_registrationLocation")
                .HasColumnName(nameof(LegalMerchant.RegistrationLocation))
                .HasMaxLength(LegalMerchant.RegistrationLocationMaxLength);

            c.Property<string?>("_corporationName")
                .HasColumnName(nameof(LegalMerchant.CorporationName))
                .HasMaxLength(Name.MaxLength);

            c.Property("_type")
                .HasColumnName("Type")
                .HasConversion<int>();
        });

        builder.OwnsMany(c => c.Logs, c =>
        {
            c.ToTable("ContractLogs").HasKey("Id");
            
            c.Property<long>("Id").ValueGeneratedOnAdd();
            c.WithOwner().HasForeignKey("ContractId");

            c.Property(p => p.Data)
                .HasJsonPropertyName("Data")
                .HasConversion(c => JsonConvert.SerializeObject(c, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                               c => JsonConvert.DeserializeObject<ContractLogData>(c, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));

            c.Property(p => p.Version)
                .HasColumnName("State");

            c.UsePropertyAccessMode(PropertyAccessMode.Field);
        });

    }
}
