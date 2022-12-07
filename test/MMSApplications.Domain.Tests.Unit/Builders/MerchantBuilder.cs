using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class MerchantBuilder
{
    public LegalMerchant BuildOfLegal()
    {
        return LegalMerchant.Create
            (firstName: Name.Create(Constants.Merchant.FirstName).Value,
            lastName: Name.Create(Constants.Merchant.LastName).Value,
            enFirstName: Constants.Merchant.EnFirstName,
            enLastName: Constants.Merchant.EnLastName,
            nationalCode: NationalCode.Create(Constants.Merchant.NationalCode).Value,
            birthDate: Constants.Merchant.BirthDate,
            fatherName: Constants.Merchant.FatherName,
            enFatherName: Constants.Merchant.EnFatherName,
            corporationNationalId: Constants.Merchant.CorporationNationalId,
            registrationNumber: Constants.Merchant.RegistrationNumber,
            registrationDate: Constants.Merchant.RegistrationDate,
            corporationName: Constants.Merchant.CorporationName,
            registrationLocation: Constants.Merchant.RegistrationLocation).Value;
    }

    public ActualMerchant BuildOfActual()
    {
        return ActualMerchant.Create
            (firstName: Name.Create(Constants.Merchant.FirstName).Value,
            lastName: Name.Create(Constants.Merchant.LastName).Value,
            enFirstName: Constants.Merchant.EnFirstName,
            enLastName: Constants.Merchant.EnLastName,
            nationalCode: NationalCode.Create(Constants.Merchant.NationalCode).Value,
            birthDate: Constants.Merchant.BirthDate,
            fatherName: Constants.Merchant.FatherName,
            enFatherName: Constants.Merchant.EnFatherName).Value;
    }
}
