using CSharpFunctionalExtensions;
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

    private IList<Error> _errors = new List<Error>();

    public ActualMerchantBuilder WithName(string firstName, string lastName)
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

    public ActualMerchantBuilder WithEnName(string firstName, string lastName)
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

    public ActualMerchantBuilder WithNationalCode(string value)
    {
        var result = NationalCode.Create(value);

        if (result.IsFailure)
            _errors.Add(result.Error);
        else
            _nationalCode = result.Value;

        return this;
    }

    public ActualMerchantBuilder WithBirthDate(DateTime? value)
    {
        _birthDate = value;
        return this;
    }

    public ActualMerchantBuilder WithFatherName(string? faName, string? enName)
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

    internal Result<ActualMerchant, Error[]> Build()
    {
        if (_errors.Any())
            return _errors.ToArray();

        var result =
            ActualMerchant.Create
            (_firstName, _lastName, _enFirstName, _enLastName,
            _nationalCode, _birthDate, _fatherName, _enFatherName);

        if (result.IsFailure)
        {
            _errors.Add(result.Error);
            return _errors.ToArray();
        }

        return result.Value;
    }
}
