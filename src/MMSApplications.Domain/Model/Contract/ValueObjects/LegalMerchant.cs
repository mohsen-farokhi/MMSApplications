using CSharpFunctionalExtensions;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Model.Contract.ValueObjects;

public class LegalMerchant : Merchant
{
    #region Constant(s)
    public const int CorporationNationalIdMaxLength = 50;
    public const int RegistrationNumberMaxLength = 50;
    public const int RegistrationLocationMaxLength = 200;
    #endregion /Constant(s)

    public static Result<LegalMerchant, Error> Create
        (Name firstName, Name lastName, string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate, string? fatherName, string? enFatherName,
        string? corporationNationalId, string? registrationNumber, DateTime? registrationDate,
        string? corporationName, string? registrationLocation)
    {
        // **************************************************
        var merchantResult = InitialMerchant
            (firstName, lastName, enFirstName, enLastName,
            nationalCode, birthDate, fatherName, enFatherName);

        if (merchantResult.IsFailure)
            return merchantResult.Value;
        // **************************************************

        // **************************************************
        corporationNationalId = Framework.Core.String.Fix(corporationNationalId);

        if (corporationNationalId?.Length > CorporationNationalIdMaxLength)
            return Errors.General.InvalidLength(nameof(corporationNationalId));
        // **************************************************

        // **************************************************
        registrationNumber = Framework.Core.String.Fix(registrationNumber);

        if (registrationNumber?.Length > RegistrationNumberMaxLength)
            return Errors.General.InvalidLength(nameof(registrationNumber));
        // **************************************************

        // **************************************************
        corporationName = Framework.Core.String.Fix(corporationName);
        Name corporationNameValue = null;

        if (corporationName != null)
        {
            var corporationNameResult = Name.Create(corporationName);

            if (corporationNameResult.IsFailure)
                return corporationNameResult.Error;

            corporationNameValue = corporationNameResult.Value;
        }
        // **************************************************

        // **************************************************
        registrationLocation = Framework.Core.String.Fix(registrationLocation);

        if (registrationLocation?.Length > RegistrationLocationMaxLength)
            return Errors.General.InvalidLength(nameof(registrationLocation));
        // **************************************************

        return new LegalMerchant
                (firstName, lastName, enFirstName, enLastName,
                nationalCode, birthDate, fatherName, enFatherName,
                corporationNationalId, registrationNumber, registrationDate,
                corporationNameValue, registrationLocation);
    }

    private LegalMerchant
        (Name firstName, Name lastName, string? enFirstName, string? enLastName,
        NationalCode nationalCode, DateTime? birthDate, string? fatherName, string? enFatherName,
        string? corporationNationalId, string? registrationNumber, DateTime? registrationDate,
        Name? corporationName, string? registrationLocation) :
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
    public Name? CorporationName { get; private set; }
    public string? RegistrationLocation { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }

}
