using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.Builders;

public class LegalMerchantBuilder
{
    private Name _firstName;
    private Name _lastName;
    private Name? _enFirstName;
    private Name? _enLastName;
    private DateTime? _birthDate;
    private Name? _fatherName;
    private Name? _enFatherName;
    private string? _corporationNationalId;
    private string? _registrationNumber;
    private DateTime? _registrationDate;
    private string? _corporationName;
    private string _registrationLocation;
    private NationalCode _nationalCode;

    private IList<Error> _errors = new List<Error>();

    public LegalMerchantBuilder WithName(string firstName, string lastName)
    {
        // **************************************************
        var firstNameResult = Name.Create(firstName);

        if (firstNameResult.IsFailure)
            _errors.Add(firstNameResult.Error);
        else
            _firstName = firstNameResult.Value;
        // **************************************************

        // **************************************************
        var lastNameResult = Name.Create(lastName);

        if (lastNameResult.IsFailure)
            _errors.Add(lastNameResult.Error);
        else
            _lastName = lastNameResult.Value;
        // **************************************************

        return this;
    }

    public LegalMerchantBuilder WithEnName(string firstName, string lastName)
    {
        // **************************************************
        firstName = Framework.Core.String.Fix(firstName);

        if (firstName != null)
        {
            var firstNameResult = Name.Create(firstName);

            if (firstNameResult.IsFailure)
                _errors.Add(firstNameResult.Error);
            else
                _enFirstName = firstNameResult.Value;
        }
        // **************************************************

        // **************************************************
        lastName = Framework.Core.String.Fix(lastName);

        if (lastName != null)
        {
            var lastNameResult = Name.Create(lastName);

            if (lastNameResult.IsFailure)
                _errors.Add(lastNameResult.Error);
            else
                _enLastName = lastNameResult.Value;
        }
        // **************************************************

        return this;
    }

    public LegalMerchantBuilder WithNationalCode(string value)
    {
        var result = NationalCode.Create(value);

        if (result.IsFailure)
            _errors.Add(result.Error);
        else
            _nationalCode = result.Value;

        return this;
    }

    public LegalMerchantBuilder WithBirthDate(DateTime? value)
    {
        _birthDate = value;
        return this;
    }

    public LegalMerchantBuilder WithFatherName(string? faName, string? enName)
    {
        // **************************************************
        faName = Framework.Core.String.Fix(faName);

        if (faName != null)
        {
            var result = Name.Create(faName);

            if (result.IsFailure)
                _errors.Add(result.Error);
            else
                _fatherName = result.Value;
        }
        // **************************************************

        // **************************************************
        enName = Framework.Core.String.Fix(enName);

        if (enName != null)
        {
            var result = Name.Create(enName);

            if (result.IsFailure)
                _errors.Add(result.Error);
            else
                _enFatherName = result.Value;
        }
        // **************************************************

        return this;
    }

    public LegalMerchantBuilder WithCorporationName(string? value)
    {
        _corporationName = value;

        //value = Framework.Core.String.Fix(value);

        //if (value != null)
        //{
        //    var result = Name.Create(value);

        //    if (result.IsFailure)
        //        _errors.Add(result.Error);
        //    else
        //        _corporationName = result.Value;
        //}

        return this;
    }

    public LegalMerchantBuilder WithCorporationNationalId(string? value)
    {
        _corporationNationalId = value;
        return this;
    }

    public LegalMerchantBuilder WithRegistrationNumber(string? value)
    {
        _registrationNumber = value;
        return this;
    }

    public LegalMerchantBuilder WithRegistrationDate(DateTime? value)
    {
        _registrationDate = value;
        return this;
    }

    public LegalMerchantBuilder WithRegistrationLocation(string? value)
    {
        _registrationLocation = value;
        return this;
    }

    internal Result<LegalMerchant, Error[]> Build()
    {
        if (_errors.Any())
            return _errors.ToArray();

        var result =
            LegalMerchant.Create
            (_firstName, _lastName, _enFirstName, _enLastName,
            _nationalCode, _birthDate, _fatherName, _enFatherName,
            _corporationNationalId, _registrationNumber, _registrationDate,
            _corporationName, _registrationLocation);

        if (result.IsFailure)
        {
            _errors.Add(result.Error);
            return _errors.ToArray();
        }

        return result.Value;
    }
}