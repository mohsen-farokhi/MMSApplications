using FluentAssertions;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class ShopTests
{
    [Fact]
    public void Initialization_shop_with_constructor_values()
    {
        var shop = new ShopBuilder().Build();

        shop.BusinessLicense.Should().Be(Constants.Shop.BusinessLicense);
        shop.NationalCode.Value.Should().Be(Constants.Shop.NationalCode);
        shop.Address.PostalCode.Value.Should().Be(Constants.Shop.PostalCode);
        shop.Address.Value.Should().Be(Constants.Shop.Address);
        shop.ContactInfo.PhoneNumber1.Value.Should().Be(Constants.Shop.ShopPhoneNumber1);
        shop.ContactInfo.PhoneNumber2.Value.Should().Be(Constants.Shop.ShopPhoneNumber2);
        shop.Name.Value.Should().Be(Constants.Shop.ShopName);
        shop.EnName.Value.Should().Be(Constants.Shop.ShopEnName);
        shop.OwnerName.Value.Should().Be(Constants.Shop.OwnerName);
        shop.OwnerLastName.Value.Should().Be(Constants.Shop.OwnerLastName);
        shop.ReceiptName.Should().Be(Constants.Shop.ReceiptName);
        shop.PropertyTypeId.Should().Be(Constants.Shop.PropertyTypeId);
        shop.SuggestedPSPTypeId.Should().Be(Constants.Shop.SuggestedPSPTypeId);
        shop.ProjectTypeId.Should().Be(Constants.Shop.ProjectTypeId);
        shop.GroupId.Should().Be(Constants.Shop.GroupId);
        shop.Supporter.Should().Be(Constants.Shop.Supporter);
        shop.BusinessTypeId.Should().Be(Constants.Shop.BusinessTypeId);
        shop.SubBusinessTypeId.Should().Be(Constants.Shop.SubBusinessTypeId);
    }
}
