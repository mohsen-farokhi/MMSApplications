using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public abstract class Merchant : ValueObject
{
    protected static Result<Error> InitialMerchant
        (Name firstName, Name lastName,
        string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate,
        string? fatherName, string? enFatherName)
    {
        if (firstName is null)
            return Errors.General.ValueIsRequired(nameof(firstName));

        if (lastName is null)
            return Errors.General.ValueIsRequired(nameof(lastName));

        if (birthDate.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(birthDate));

        if (nationalCode is null)
            return Errors.General.ValueIsRequired(nameof(nationalCode));

        // **************************************************
        enFirstName = Framework.Core.String.Fix(enFirstName);

        if (enFirstName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength(nameof(enFirstName));
        // **************************************************

        // **************************************************
        enLastName = Framework.Core.String.Fix(enLastName);

        if (enLastName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength(nameof(enLastName));
        // **************************************************

        // **************************************************
        fatherName = Framework.Core.String.Fix(fatherName);

        if (fatherName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength(nameof(fatherName));
        // **************************************************

        // **************************************************
        enFatherName = Framework.Core.String.Fix(enFatherName);

        if (enFatherName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength(nameof(enFatherName));
        // **************************************************

        return new Result<Error>();
    }

    protected Merchant()
    {
    }

    protected Merchant(Name firstName, Name lastName,
        string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate,
        string? fatherName, string? enFatherName)
    {
        FirstName = firstName;
        LastName = lastName;
        EnFirstName = enFirstName;
        EnLastName = enLastName;
        NationalCode = nationalCode;
        BirthDate = birthDate;
        FatherName = fatherName;
        EnFatherName = enFatherName;
    }

    public Name FirstName { get; private set; }
    public Name LastName { get; private set; }
    public string? EnFirstName { get; private set; }
    public string? EnLastName { get; private set; }
    public NationalCode NationalCode { get; private set; }
    public DateTime? BirthDate { get; private set; }
    public string? FatherName { get; private set; }
    public string? EnFatherName { get; private set; }
}
