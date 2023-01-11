using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MMSApplications.Infrastructure.Persistence.Mappings;

internal class ShopMapping : IEntityTypeConfiguration<Shop>
{
    public void Configure(EntityTypeBuilder<Shop> builder)
    {
        builder.ToTable("Shops");

        builder.OwnsOne(s => s.Address, s =>
        {
            s.Property(c => c.Value)
                .HasColumnName(nameof(Address))
                .HasMaxLength(Address.MaxLength)
                .IsRequired();

            s.Property(c => c.PostalCode)
                .HasColumnName(nameof(Address.PostalCode))
                .HasMaxLength(PostalCode.FixLength)
                .IsUnicode(false)
                .IsRequired()
                .HasConversion(c => c.Value, c => PostalCode.Create(c).Value);
        });

        builder.Property(s => s.Name)
            .HasColumnName(nameof(Shop.Name))
            .HasMaxLength(Name.MaxLength)
            .IsRequired()
            .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.EnName)
                        .HasColumnName(nameof(Shop.EnName))
                        .HasMaxLength(Name.MaxLength)
                        .IsUnicode(false)
                        .IsRequired()
                        .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.OwnerName)
                        .HasColumnName(nameof(Shop.OwnerName))
                        .HasMaxLength(Name.MaxLength)
                        .IsRequired()
                        .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.OwnerLastName)
                        .HasColumnName(nameof(Shop.OwnerLastName))
                        .HasMaxLength(Name.MaxLength)
                        .IsRequired()
                        .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.ReceiptName)
                        .HasColumnName(nameof(Shop.ReceiptName))
                        .HasMaxLength(Name.MaxLength)
                        .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.Supporter)
                        .HasColumnName(nameof(Shop.Supporter))
                        .HasMaxLength(Name.MaxLength)
                        .HasConversion(c => c.Value, c => Name.Create(c).Value);

        builder.Property(s => s.NationalCode)
                        .HasColumnName(nameof(Shop.NationalCode))
                        .HasMaxLength(NationalCode.FixLength)
                        .IsUnicode(false)
                        .IsRequired()
                        .HasConversion(c => c.Value, c => NationalCode.Create(c).Value);

        builder.OwnsOne(s => s.ContactInfo, s =>
        {
            s.Property(c => c.PhoneNumber1)
                .HasColumnName(nameof(ContactInfo.PhoneNumber1))
                .HasMaxLength(CellPhoneNumber.FixLength)
                .IsUnicode(false)
                .IsRequired()
                .HasConversion(c => c.Value, c => CellPhoneNumber.Create(c).Value);

            s.Property(c => c.PhoneNumber2)
                                .HasColumnName(nameof(ContactInfo.PhoneNumber2))
                                .HasMaxLength(CellPhoneNumber.FixLength)
                                .IsUnicode(false)
                                .IsRequired()
                                .HasConversion(c => c.Value, c => CellPhoneNumber.Create(c).Value);
        });

        builder.Property(s => s.BusinessLicense)
            .HasMaxLength(Shop.BusinessLicenseMaxLength)
            .IsUnicode(false)
            .IsRequired();
    }
}
