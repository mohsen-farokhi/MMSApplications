using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class ActualMerchant : Merchant
{
    internal static new Result<ActualMerchant, Error> Create
        (Name firstName, Name lastName, Name? enFirstName, Name? enLastName,
        NationalCode nationalCode, DateTime? birthDate, Name? fatherName, Name? enFatherName)
    {
        // **************************************************
        var merchantResult = Create
            (firstName, lastName, nationalCode, birthDate);

        if (merchantResult.IsFailure)
            return merchantResult.Value;
        // **************************************************

        return new ActualMerchant
            (firstName, lastName, enFirstName, enLastName,
            nationalCode, birthDate, fatherName, enFatherName);
    }

    private ActualMerchant
        (Name firstName, Name lastName, Name? enFirstName, Name? enLastName,
        NationalCode nationalCode, DateTime? birthDate, Name? fatherName, Name? enFatherName) :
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
