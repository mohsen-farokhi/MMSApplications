using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class LegalMerchant : Merchant
{
    public static Result<LegalMerchant, Error> Create
        (Name firstName, Name lastName, 
        string? enFirstName, string? enLastName)
    {
        if (firstName is null)
            return Errors.General.ValueIsRequired("FirstName");

        if (lastName is null)
            return Errors.General.ValueIsRequired("LastName");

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

        return new LegalMerchant
            (firstName, lastName, enFirstName, enLastName);
    }

    private LegalMerchant
        (Name firstName, Name lastName, string? enFirstName, string? enLastName) :
         base(firstName, lastName, enFirstName, enLastName)
    {
    }

    private LegalMerchant()
    {
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }

}
