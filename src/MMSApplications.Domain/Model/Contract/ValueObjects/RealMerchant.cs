using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class RealMerchant : Merchant
{
    public static Result<RealMerchant, Error> Create
        (string firstName, string lastName,
        CellPhoneNumber cellPhoneNumber, DateTime? birthDate)
    {
        // **************************************************
        firstName = Framework.Core.String.Fix(firstName);

        if (firstName is null)
            return Errors.General.ValueIsRequired("FirstName");

        if (firstName.Length > FirstNameMaxLength)
            return Errors.General.InvalidLength("FirstName");
        // **************************************************

        // **************************************************
        lastName = Framework.Core.String.Fix(lastName);

        if (lastName is null)
            return Errors.General.ValueIsRequired("LastName");

        if (lastName.Length > LastNameMaxLength)
            return Errors.General.InvalidLength("LastName");
        // **************************************************

        if (cellPhoneNumber is null)
            return Errors.General.ValueIsRequired("CellPhoneNumber");

        if (birthDate.HasValue == false)
            return Errors.General.ValueIsRequired("BirthDate");

        return new RealMerchant
            (firstName, lastName, cellPhoneNumber, birthDate.Value);
    }

    private RealMerchant
        (string firstName, string lastName, CellPhoneNumber cellPhoneNumber, DateTime birthDate) :
        base(firstName, lastName, cellPhoneNumber)
    {
        BirthDate = birthDate;
    }

    private RealMerchant()
    {
    }

    public DateTime BirthDate { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
        yield return CellPhoneNumber;
        yield return BirthDate;
    }
}
