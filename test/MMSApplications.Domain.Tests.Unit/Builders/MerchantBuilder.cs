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
            enLastName: Constants.Merchant.EnLastName).Value;
    }

    public ActualMerchant BuildOfActual()
    {
        return ActualMerchant.Create
            (firstName: Name.Create(Constants.Merchant.FirstName).Value,
            lastName: Name.Create(Constants.Merchant.LastName).Value,
            birthDate: DateTime.Now.AddYears(30),
            enFirstName: Constants.Merchant.EnFirstName,
            enLastName: Constants.Merchant.EnLastName,
            fatherName: Constants.Merchant.FatherName,
            enFatherName: Constants.Merchant.EnFatherName).Value;
    }
}
