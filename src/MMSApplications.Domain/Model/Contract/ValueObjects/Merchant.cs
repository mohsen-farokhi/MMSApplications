using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public abstract class Merchant : ValueObject
{
    protected static Result<Error> Create
        (Name firstName, Name lastName,
        NationalCode nationalCode, DateTime? birthDate)
    {
        if (firstName is null)
            return Errors.General.ValueIsRequired(nameof(firstName));

        if (lastName is null)
            return Errors.General.ValueIsRequired(nameof(lastName));

        if (birthDate.HasValue == false)
            return Errors.General.ValueIsRequired(nameof(birthDate));

        if (nationalCode is null)
            return Errors.General.ValueIsRequired(nameof(nationalCode));

        return new Result<Error>();
    }

    protected Merchant()
    {
    }

    protected Merchant(Name firstName, Name lastName,
        Name? enFirstName, Name? enLastName,
        NationalCode nationalCode, DateTime? birthDate,
        Name? fatherName, Name? enFatherName)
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
    public Name? EnFirstName { get; private set; }
    public Name? EnLastName { get; private set; }
    public NationalCode NationalCode { get; private set; }
    public DateTime? BirthDate { get; private set; }
    public Name? FatherName { get; private set; }
    public Name? EnFatherName { get; private set; }
}
