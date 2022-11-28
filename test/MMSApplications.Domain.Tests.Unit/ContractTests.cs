using FluentAssertions;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Tests.Unit;

public class ContractTests
{
    [Fact]
    public void Test1()
    {
        //https://enterprisecraftsmanship.com/posts/functional-c-handling-failures-input-errors/

        //var person = new Person();
        

        var cellPhoneNumber = CellPhoneNumber.Create("09120717168").Value;
        var accountInfo = AccountInfo.Create("0200111447003");
        var merchant = RealMerchant.Create("firstName", "lastName", cellPhoneNumber, DateTime.Now.AddYears(-30).Date);
        var contractNo = ContractNo.Create("123456");

        var shop = Shop.Create
            ("1234567",
            NationalCode.Create("0550000933").Value,
            Address.Create(PostalCode.Create("1234567890").Value, "address").Value,
            ContactInfo.Create(CellPhoneNumber.Create("09120717168").Value, CellPhoneNumber.Create("09120717168").Value).Value,
            "name", "enname");

        var contract = Contract.Create(merchant: merchant.Value, accountInfo.Value, contractNo.Value, shop.Value).Value;

        var realMerchant = (RealMerchant)contract.Merchant;

        realMerchant.FirstName.Should().Be(merchant.Value.FirstName);
        realMerchant.LastName.Should().Be(merchant.Value.LastName);
        realMerchant.CellPhoneNumber.Should().Be(merchant.Value.CellPhoneNumber);
        realMerchant.BirthDate.Should().Be(DateTime.Now.AddYears(-30).Date);
    }
}