using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class LegalMerchant : Merchant
{
    public static Result<LegalMerchant, Error> Create
        (string firstName, string lastName, CellPhoneNumber cellPhoneNumber)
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

        return new LegalMerchant
            (firstName, lastName, cellPhoneNumber);
    }

    private LegalMerchant
        (string firstName, string lastName, CellPhoneNumber cellPhoneNumber) :
         base(firstName, lastName, cellPhoneNumber)
    {
    }

    private LegalMerchant()
    {
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
        yield return CellPhoneNumber;
    }

}
