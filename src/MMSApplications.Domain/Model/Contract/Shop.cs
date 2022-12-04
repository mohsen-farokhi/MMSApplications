using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Shop : Entity<long>
{
    #region Constant(s)
    public const int BusinessLicenseMaxLength = 20;
    public const int ReceiptNameMaxLength = 50;
    public const int SupporterNameMaxLength = 50;
    #endregion /Constant(s)

    public static Result<Shop, Error> Create
        (string businessLicense, NationalCode nationalCode,
        Address address, ContactInfo contactInfo,
        Name name, Name enName, short? businessTypeId, short? subBusinessTypeId,
        Name ownerName, Name ownerLastName, string? receiptName, int? propertyTypeId,
        int? suggestedPSPTypeId, short? projectTypeId, short? groupId, string? supporter)
    {
        // **************************************************
        businessLicense = Framework.Core.String.Fix(businessLicense);

        if (businessLicense is null)
            return Errors.General.ValueIsRequired("BusinessLicense");

        if (businessLicense.Length > BusinessLicenseMaxLength)
            return Errors.General.InvalidLength("BusinessLicense");
        // **************************************************

        // **************************************************
        receiptName = Framework.Core.String.Fix(receiptName);

        if (receiptName?.Length > ReceiptNameMaxLength)
            return Errors.General.InvalidLength("ReceiptName");
        // **************************************************

        // **************************************************
        supporter = Framework.Core.String.Fix(supporter);

        if (supporter?.Length > SupporterNameMaxLength)
            return Errors.General.InvalidLength("SupporterName");
        // **************************************************

        if (ownerName is null)
            return Errors.General.ValueIsRequired("OwnerName");

        if (ownerLastName is null)
            return Errors.General.ValueIsRequired("OwnerLastName");

        if (name is null)
            return Errors.General.ValueIsRequired("Name");

        if (nationalCode is null)
            return Errors.General.ValueIsRequired("NationalCode");

        if (address is null)
            return Errors.General.ValueIsRequired("Address");

        if (contactInfo is null)
            return Errors.General.ValueIsRequired("ContactInfo");

        if (businessTypeId.HasValue == false)
            return Errors.General.ValueIsRequired("BusinessTypeId");

        if (subBusinessTypeId.HasValue == false)
            return Errors.General.ValueIsRequired("SubBusinessTypeId");

        if (projectTypeId.HasValue == false)
            return Errors.General.ValueIsRequired("ProjectTypeId");

        if (groupId.HasValue == false)
            return Errors.General.ValueIsRequired("GroupId");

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
        string? receiptName, int? propertyTypeId,
        int? suggestedPSPTypeId, short projectTypeId, short groupId,
        string? supporter)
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
    public string? ReceiptName { get; private set; }
    public string? Supporter { get; private set; }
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
}
