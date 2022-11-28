using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract;

public class Shop : Entity<long>
{
    #region Constant(s)
    public const int BusinessLicenseMaxLength = 20;
    #endregion /Constant(s)

    public static Result<Shop, Error> Create
        (string businessLicense, NationalCode nationalCode,
        Address address, ContactInfo contactInfo)
    {
        // **************************************************
        businessLicense = Framework.Core.String.Fix(businessLicense);

        if (businessLicense is null)
            return Errors.General.ValueIsRequired("BusinessLicense");

        if (businessLicense.Length > BusinessLicenseMaxLength)
            return Errors.General.InvalidLength("BusinessLicense");
        // **************************************************

        if (nationalCode is null)
            return Errors.General.ValueIsRequired("NationalCode");

        if (address is null)
            return Errors.General.ValueIsRequired("Address");

        if (contactInfo is null)
            return Errors.General.ValueIsRequired("ContactInfo");

        return new Shop(businessLicense, nationalCode, address, contactInfo);
    }

    private Shop()
    {
    }

    private Shop
        (string businessLicense, NationalCode nationalCode,
        Address address, ContactInfo contactInfo)
    {
        NationalCode = nationalCode;
        BusinessLicense = businessLicense;
        Address = address;
        ContactInfo = contactInfo;
    }

    public string BusinessLicense { get; private set; }
    public NationalCode NationalCode { get; set; }
    public Address Address { get; private set; }
    public ContactInfo ContactInfo { get; private set; }
}
