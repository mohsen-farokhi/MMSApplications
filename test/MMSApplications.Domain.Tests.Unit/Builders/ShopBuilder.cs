using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Tests.Unit.Builders;

internal class ShopBuilder
{
    public Shop Build()
    {
        return Shop.Create
            (businessLicense: Constants.Shop.BusinessLicense,
            nationalCode: NationalCode.Create(Constants.Shop.NationalCode).Value,
            address: Address.Create(PostalCode.Create(Constants.Shop.PostalCode).Value, Constants.Shop.Address).Value,
            contactInfo: ContactInfo.Create(CellPhoneNumber.Create(Constants.Shop.ShopPhoneNumber1).Value, CellPhoneNumber.Create(Constants.Shop.ShopPhoneNumber2).Value).Value,
            name: Name.Create(Constants.Shop.ShopName).Value,
            enName: Name.Create(Constants.Shop.ShopEnName).Value,
            businessTypeId: Constants.Shop.BusinessTypeId,
            subBusinessTypeId: Constants.Shop.SubBusinessTypeId,
            ownerName: Name.Create(Constants.Shop.OwnerName).Value,
            ownerLastName: Name.Create(Constants.Shop.OwnerLastName).Value,
            receiptName: Constants.Shop.ReceiptName,
            propertyTypeId: Constants.Shop.PropertyTypeId,
            suggestedPSPTypeId: Constants.Shop.SuggestedPSPTypeId,
            projectTypeId: Constants.Shop.ProjectTypeId,
            groupId: Constants.Shop.GroupId,
            supporter: Constants.Shop.Supporter).Value;
    }
}
