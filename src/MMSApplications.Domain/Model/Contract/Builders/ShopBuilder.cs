using CSharpFunctionalExtensions;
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

    private IList<Error> _errors = new List<Error>();

    public ShopBuilder WithBusinessLicense(string value)
    {
        _businessLicense = value;
        return this;
    }

    public ShopBuilder WithNationalCode(string value)
    {
        var result = NationalCode.Create(value);

        if (result.IsFailure)
            _errors.Add(result.Error);
        else
            _nationalCode = result.Value;

        return this;
    }

    public ShopBuilder WithAddress(string postalCode, string address)
    {
        var postalCodeResult = PostalCode.Create(postalCode);

        if (postalCodeResult.IsFailure)
            _errors.Add(postalCodeResult.Error);
        else
        {
            var result = Address.Create(postalCodeResult.Value, address);

            if (result.IsFailure)
                _errors.Add(result.Error);
            else
                _address = result.Value;
        }

        return this;
    }

    public ShopBuilder WithContactInfo(string phoneNumber1, string phoneNumber2)
    {
        // **************************************************
        var phoneNumber1Result = CellPhoneNumber.Create(phoneNumber1);

        if (phoneNumber1Result.IsFailure)
            _errors.Add(phoneNumber1Result.Error);
        // **************************************************

        // **************************************************
        var phoneNumber2Result = CellPhoneNumber.Create(phoneNumber2);

        if (phoneNumber2Result.IsFailure)
            _errors.Add(phoneNumber2Result.Error);
        // **************************************************

        if (phoneNumber1Result.IsSuccess &&
            phoneNumber2Result.IsSuccess)
        {
            var result = ContactInfo.Create
            (phoneNumber1Result.Value, phoneNumber2Result.Value);

            if (result.IsFailure)
                _errors.Add(result.Error);
            else
                _contactInfo = result.Value;
        }

        return this;
    }

    public ShopBuilder WithShopName(string faName, string enName)
    {
        // **************************************************
        var faNameResult = Name.Create(faName);

        if (faNameResult.IsFailure)
            _errors.Add(faNameResult.Error);
        else
            _faName = faNameResult.Value;
        // **************************************************

        // **************************************************
        var enNameResult = Name.Create(enName);

        if (enNameResult.IsFailure)
            _errors.Add(enNameResult.Error);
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

        if (firstNameResult.IsFailure)
            _errors.Add(firstNameResult.Error);
        else
            _ownerName = firstNameResult.Value;
        // **************************************************

        // **************************************************
        var lastNameResult = Name.Create(lastName);

        if (lastNameResult.IsFailure)
            _errors.Add(lastNameResult.Error);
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

            if (result.IsFailure)
                _errors.Add(result.Error);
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

            if (result.IsFailure)
                _errors.Add(result.Error);
            else
                _supporter = result.Value;
        }
        // **************************************************

        return this;
    }

    internal Result<Shop, Error[]> Build()
    {
        if (_errors.Any())
            return _errors.ToArray();

        var result = Shop.Create
            (_businessLicense, _nationalCode, _address, _contactInfo,
            _faName, _enName, _businessTypeId, _subBusinessTypeId, _ownerName,
            _ownerLastName, _receiptName, _propertyTypeId, _suggestedPSPTypeId,
            _projectTypeId, _groupId, _supporter);

        if (result.IsFailure)
        {
            _errors.Add(result.Error);
            return _errors.ToArray();
        }

        return result.Value;
    }
}
