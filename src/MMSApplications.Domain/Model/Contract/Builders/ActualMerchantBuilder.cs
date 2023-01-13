using FluentResults;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.Builders;

public class ActualMerchantBuilder
{
    private Name _firstName;
    private Name _lastName;
    private Name? _enFirstName;
    private Name? _enLastName;
    private Name? _fatherName;
    private Name? _enFatherName;
    private NationalCode _nationalCode;
    private DateTime? _birthDate;

    private readonly Result _result = new();

    public ActualMerchantBuilder WithName
        (string firstName, string lastName)
    {
        // **************************************************
        var firstNameResult = Name.Create(firstName);

        if (firstNameResult.IsFailed)
            _result.WithErrors(firstNameResult.Errors);
        else
            _firstName = firstNameResult.Value;
        // **************************************************

        // **************************************************
        var lastNameResult = Name.Create(lastName);

        if (lastNameResult.IsFailed)
            _result.WithErrors(firstNameResult.Errors);
        else
            _lastName = lastNameResult.Value;
        // **************************************************

        return this;
    }

    public ActualMerchantBuilder WithEnName(string firstName, string lastName)
    {
        // **************************************************
        firstName = Framework.Core.String.Fix(firstName);

        if (firstName != null)
        {
            var firstNameResult = Name.Create(firstName);

            if (firstNameResult.IsFailed)
                _result.WithErrors(firstNameResult.Errors);
            else
                _enFirstName = firstNameResult.Value;
        }
        // **************************************************

        // **************************************************
        lastName = Framework.Core.String.Fix(lastName);

        if (lastName != null)
        {
            var lastNameResult = Name.Create(lastName);

            if (lastNameResult.IsFailed)
                _result.WithErrors(lastNameResult.Errors);
            else
                _enLastName = lastNameResult.Value;
        }
        // **************************************************

        return this;
    }

    public ActualMerchantBuilder WithNationalCode(string value)
    {
        var result = NationalCode.Create(value);

        if (result.IsFailed)
            _result.WithErrors(result.Errors);
        else
            _nationalCode = result.Value;

        return this;
    }

    public ActualMerchantBuilder WithBirthDate(DateTime? value)
    {
        _birthDate = value;
        return this;
    }

    public ActualMerchantBuilder WithFatherName
        (string? faName, string? enName)
    {
        // **************************************************
        faName = Framework.Core.String.Fix(faName);

        if (faName != null)
        {
            var result = Name.Create(faName);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _fatherName = result.Value;
        }
        // **************************************************

        // **************************************************
        enName = Framework.Core.String.Fix(enName);

        if (enName != null)
        {
            var result = Name.Create(enName);

            if (result.IsFailed)
                _result.WithErrors(result.Errors);
            else
                _enFatherName = result.Value;
        }
        // **************************************************

        return this;
    }

    internal Result<ActualMerchant> Build()
    {
        if (_result.IsFailed)
            return _result;

        var result =
            ActualMerchant.Create
            (_firstName, _lastName, _enFirstName, _enLastName,
            _nationalCode, _birthDate, _fatherName, _enFatherName);

        return result;
    }
}
