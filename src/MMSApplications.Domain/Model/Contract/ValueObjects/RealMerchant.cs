using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ActualMerchant : Merchant
{
    public static Result<ActualMerchant, Error> Create
        (Name firstName, Name lastName, DateTime? birthDate,
        string? enFirstName, string? enLastName,
        string? fatherName, string? enFatherName)
    {
        if (firstName is null)
            return Errors.General.ValueIsRequired("FirstName");

        if (lastName is null)
            return Errors.General.ValueIsRequired("LastName");

        if (birthDate.HasValue == false)
            return Errors.General.ValueIsRequired("BirthDate");

        // **************************************************
        fatherName = Framework.Core.String.Fix(fatherName);

        if (fatherName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength("FatherName");
        // **************************************************

        // **************************************************
        enFatherName = Framework.Core.String.Fix(enFatherName);

        if (enFatherName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength("EnFatherName");
        // **************************************************

        // **************************************************
        enFirstName = Framework.Core.String.Fix(enFirstName);

        if (enFirstName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength("EnFirstName");
        // **************************************************

        // **************************************************
        enLastName = Framework.Core.String.Fix(enLastName);

        if (enLastName?.Length > Name.MaxLength)
            return Errors.General.InvalidLength("EnLastName");
        // **************************************************

        return new ActualMerchant
            (firstName, lastName, birthDate.Value,
            fatherName, enFatherName, enFirstName, enLastName);
    }

    private ActualMerchant
        (Name firstName, Name lastName, DateTime birthDate,
        string? enFirstName, string? enLastName,
        string? fatherName, string? enFatherName) :
        base(firstName, lastName, enFirstName, enLastName)
    {
        BirthDate = birthDate;
        FatherName = fatherName;
        EnFatherName = enFatherName;
    }

    private ActualMerchant()
    {
    }

    public ActualMerchant(DateTime birthDate, string? fatherName, string? enFatherName)
    {
        BirthDate = birthDate;
        FatherName = fatherName;
        EnFatherName = enFatherName;
    }

    public DateTime BirthDate { get; private set; }
    public string? FatherName { get; private set; }
    public string? EnFatherName { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
        yield return BirthDate;
    }
}
