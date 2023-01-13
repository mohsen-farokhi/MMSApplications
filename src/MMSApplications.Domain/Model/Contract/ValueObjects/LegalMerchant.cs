using FluentResults;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class LegalMerchant : Merchant
{
    #region Constant(s)
    public const int CorporationNationalIdMaxLength = 50;
    public const int RegistrationNumberMaxLength = 50;
    public const int RegistrationLocationMaxLength = 200;
    #endregion /Constant(s)

    internal static Result<LegalMerchant> Create
        (Name firstName, Name lastName, Name? enFirstName, Name? enLastName,
        NationalCode nationalCode, DateTime? birthDate, Name? fatherName, Name? enFatherName,
        string? corporationNationalId, string? registrationNumber, DateTime? registrationDate,
        string? corporationName, string? registrationLocation)
    {
        // **************************************************
        var merchantResult =
            Create(firstName, lastName, nationalCode, birthDate);

        if (merchantResult.IsFailed)
            return merchantResult;
        // **************************************************

        // **************************************************
        corporationNationalId = Framework.Core.String.Fix(corporationNationalId);

        if (corporationNationalId?.Length > CorporationNationalIdMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(corporationNationalId), CorporationNationalIdMaxLength);
        // **************************************************

        // **************************************************
        registrationNumber = Framework.Core.String.Fix(registrationNumber);

        if (registrationNumber?.Length > RegistrationNumberMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(registrationNumber), RegistrationNumberMaxLength);
        // **************************************************

        // **************************************************
        registrationLocation = Framework.Core.String.Fix(registrationLocation);

        if (registrationLocation?.Length > RegistrationLocationMaxLength)
            return Errors.General.InvalidMaxLength
                (nameof(registrationLocation), RegistrationLocationMaxLength);
        // **************************************************

        return new LegalMerchant
                (firstName, lastName, enFirstName, enLastName,
                nationalCode, birthDate, fatherName, enFatherName,
                corporationNationalId, registrationNumber, registrationDate,
                corporationName, registrationLocation);
    }

    private LegalMerchant
        (Name firstName, Name lastName, Name? enFirstName, Name? enLastName,
        NationalCode nationalCode, DateTime? birthDate, Name? fatherName, Name? enFatherName,
        string? corporationNationalId, string? registrationNumber, DateTime? registrationDate,
        string? corporationName, string? registrationLocation) :
        base(firstName, lastName, enFirstName, enLastName, nationalCode, birthDate, fatherName, enFatherName)
    {
        CorporationNationalId = corporationNationalId;
        RegistrationNumber = registrationNumber;
        RegistrationDate = registrationDate;
        CorporationName = corporationName;
        RegistrationLocation = registrationLocation;
    }

    private LegalMerchant()
    {
    }

    public string? CorporationNationalId { get; private set; }
    public string? RegistrationNumber { get; private set; }
    public DateTime? RegistrationDate { get; private set; }
    public string? CorporationName { get; private set; }
    public string? RegistrationLocation { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }

}
