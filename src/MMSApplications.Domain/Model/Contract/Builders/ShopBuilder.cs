using FluentResults;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.Builders;

public class ShopBuilder
{
    private string _businessLicense;
    private NationalCode _nationalCode;
    private Address _address;
    private ContactInfo _contactInfo;
    private Name _faName;
    private Name _enName;
    private short? _businessTypeId;
    private short? _subBusinessTypeId;
    private Name _ownerName;
    private Name _ownerLastName;
    private Name? _receiptName;
    private int? _propertyTypeId;
    private int? _suggestedPSPTypeId;
    private short? _projectTypeId;
    private short? _groupId;
    private Name? _supporter;

    private Result _result = new();

    public ShopBuilder WithBusinessLicense(string value)
    {
        _businessLicense = value;
        return this;
    }

    public ShopBuilder WithNationalCode(string value)
    {
        var result = NationalCode.Create(value);

        if (result.IsFailed)
            _result.WithErrors(result.Errors);
        else
            _nationalCode = result.Value;

        return this;
    }

    public ShopBuilder WithAddress(string postalCode, string address)
    {
        var postalCodeResult = PostalCode.Create(postalCode);

        if (postalCodeResult.IsFailed)
            _result.WithErrors(postalCodeResult.Errors);
        else
        {
            var result = Address.Create(postalCodeResult.Value, address);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _address = result.Value;
        }

        return this;
    }

    public ShopBuilder WithContactInfo(string phoneNumber)
    {
        // **************************************************
        var phoneNumberResult = CellPhoneNumber.Create(phoneNumber);

        if (phoneNumberResult.IsFailed)
            _result.WithErrors(phoneNumberResult.Errors);
        // **************************************************

        if (phoneNumberResult.IsSuccess)
        {
            var result = ContactInfo.Create(phoneNumberResult.Value);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _contactInfo = result.Value;
        }

        return this;
    }

    public ShopBuilder WithShopName(string faName, string enName)
    {
        // **************************************************
        var faNameResult = Name.Create(faName);

        if (faNameResult.IsFailed)
            _result.WithErrors(faNameResult.Errors);
        else
            _faName = faNameResult.Value;
        // **************************************************

        // **************************************************
        var enNameResult = Name.Create(enName);

        if (enNameResult.IsFailed)
            _result.WithErrors(enNameResult.Errors);
        else
            _enName = enNameResult.Value;
        // **************************************************

        return this;
    }

    public ShopBuilder WithBusinessTypeId(short? value)
    {
        _businessTypeId = value;
        return this;
    }

    public ShopBuilder WithSubBusinessTypeId(short? value)
    {
        _subBusinessTypeId = value;
        return this;
    }

    public ShopBuilder WithOwnerName(string firstName, string lastName)
    {
        // **************************************************
        var firstNameResult = Name.Create(firstName);

        if (firstNameResult.IsFailed)
            _result.WithErrors(firstNameResult.Errors);
        else
            _ownerName = firstNameResult.Value;
        // **************************************************

        // **************************************************
        var lastNameResult = Name.Create(lastName);

        if (lastNameResult.IsFailed)
            _result.WithErrors(lastNameResult.Errors);
        else
            _ownerLastName = lastNameResult.Value;
        // **************************************************

        return this;
    }

    public ShopBuilder WithReceiptName(string? value)
    {
        // **************************************************
        value = Framework.Core.String.Fix(value);

        if (value != null)
        {
            var result = Name.Create(value);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _receiptName = result.Value;
        }
        // **************************************************

        return this;
    }

    public ShopBuilder WithPropertyTypeId(int? value)
    {
        _propertyTypeId = value;
        return this;
    }

    public ShopBuilder WithSuggestedPSPTypeId(int? value)
    {
        _suggestedPSPTypeId = value;
        return this;
    }

    public ShopBuilder WithProjectTypeId(short? value)
    {
        _projectTypeId = value;
        return this;
    }

    public ShopBuilder WithGroupId(short? value)
    {
        _groupId = value;
        return this;
    }

    public ShopBuilder WithSupporter(string? value)
    {
        // **************************************************
        value = Framework.Core.String.Fix(value);

        if (value != null)
        {
            var result = Name.Create(value);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _supporter = result.Value;
        }
        // **************************************************

        return this;
    }

    internal Result<Shop> Build()
    {
        if (_result.IsFailed)
            return _result;

        var result = Shop.Create
            (_businessLicense, _nationalCode, _address, _contactInfo,
            _faName, _enName, _businessTypeId, _subBusinessTypeId, _ownerName,
            _ownerLastName, _receiptName, _propertyTypeId, _suggestedPSPTypeId,
            _projectTypeId, _groupId, _supporter);
        
        return result;
    }
}
