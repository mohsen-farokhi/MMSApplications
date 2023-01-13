using Framework.Domain;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;
using FluentResults;

namespace MMSApplications.Domain.Model.Contract;

public class Shop : Entity<long>
{
    #region Constant(s)
    public const int BusinessLicenseMaxLength = 20;
    #endregion /Constant(s)

    internal static Result<Shop> Create
        (string businessLicense, NationalCode nationalCode,
        Address address, ContactInfo contactInfo,
        Name name, Name enName, short? businessTypeId, short? subBusinessTypeId,
        Name ownerName, Name ownerLastName, Name? receiptName, int? propertyTypeId,
        int? suggestedPSPTypeId, short? projectTypeId, short? groupId, Name? supporter)
    {
        // **************************************************
        businessLicense = Framework.Core.String.Fix(businessLicense);

        if (businessLicense is null)
            return Errors.General.ValueIsRequired(nameof(businessLicense));

        if (businessLicense?.Length > BusinessLicenseMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(businessLicense),BusinessLicenseMaxLength);
        // **************************************************

        if (ownerName is null)
            return Errors.General.ValueIsRequired(nameof(ownerName));

        if (ownerLastName is null)
            return Errors.General.ValueIsRequired(nameof(ownerLastName));

        if (name is null)
            return Errors.General.ValueIsRequired(nameof(name));

        if (nationalCode is null)
            return Errors.General.ValueIsRequired(nameof(nationalCode));

        if (address is null)
            return Errors.General.ValueIsRequired(nameof(address));

        if (contactInfo is null)
            return Errors.General.ValueIsRequired(nameof(contactInfo));

        if (businessTypeId.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(businessTypeId));

        if (subBusinessTypeId.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(subBusinessTypeId));

        if (projectTypeId.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(projectTypeId));

        if (groupId.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(groupId));

        return new Shop
            (businessLicense, nationalCode, address,
            contactInfo, name, enName, businessTypeId.Value, subBusinessTypeId.Value,
            ownerName, ownerLastName, receiptName, propertyTypeId, suggestedPSPTypeId,
            projectTypeId.Value, groupId.Value, supporter);
    }

    private Shop()
    {
    }

    private Shop
        (string businessLicense, NationalCode nationalCode,
        Address address, ContactInfo contactInfo,
        Name name, Name enName,
        short businessTypeId, short subBusinessTypeId,
        Name ownerName, Name ownerLastName,
        Name? receiptName, int? propertyTypeId,
        int? suggestedPSPTypeId, short projectTypeId, short groupId,
        Name? supporter)
    {
        NationalCode = nationalCode;
        BusinessLicense = businessLicense;
        Address = address;
        ContactInfo = contactInfo;
        Name = name;
        EnName = enName;
        BusinessTypeId = businessTypeId;
        SubBusinessTypeId = subBusinessTypeId;
        OwnerName = ownerName;
        OwnerLastName = ownerLastName;
        ReceiptName = receiptName;
        PropertyTypeId = propertyTypeId;
        SuggestedPSPTypeId = suggestedPSPTypeId;
        ProjectTypeId = projectTypeId;
        GroupId = groupId;
        Supporter = supporter;
    }

    public Name Name { get; private set; }
    public Name EnName { get; private set; }
    public Name OwnerName { get; private set; }
    public Name OwnerLastName { get; private set; }
    public Name? ReceiptName { get; private set; }
    public Name? Supporter { get; private set; }
    public string BusinessLicense { get; private set; }
    public short BusinessTypeId { get; private set; }
    public short SubBusinessTypeId { get; private set; }
    public short ProjectTypeId { get; private set; }
    public int? PropertyTypeId { get; private set; }
    public int? SuggestedPSPTypeId { get; private set; }
    public short GroupId { get; private set; }
    public NationalCode NationalCode { get; private set; }
    public Address Address { get; private set; }
    public ContactInfo ContactInfo { get; private set; }
    public long ContractId { get; private set; }
    public virtual Contract Contract { get; private set; }
}
