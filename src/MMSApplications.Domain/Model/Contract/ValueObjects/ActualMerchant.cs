using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ActualMerchant : Merchant
{
    internal static new Result<ActualMerchant, Error> Create
        (Name firstName, Name lastName, string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate, string? fatherName, string? enFatherName)
    {
        // **************************************************
        var merchantResult = Create
            (firstName, lastName, enFirstName, enLastName,
            nationalCode, birthDate, fatherName, enFatherName);

        if (merchantResult.IsFailure)
            return merchantResult.Value;
        // **************************************************

        return new ActualMerchant
            (firstName, lastName, enFirstName, enLastName,
            nationalCode, birthDate, fatherName, enFatherName);
    }

    private ActualMerchant
        (Name firstName, Name lastName, string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate, string? fatherName, string? enFatherName) :
        base(firstName, lastName, enFirstName, enLastName, nationalCode, birthDate, fatherName, enFatherName)
    {
    }

    private ActualMerchant()
    {
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }
}
