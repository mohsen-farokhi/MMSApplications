using FluentAssertions;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.SharedKernel.ValueObjects;

namespace MMSApplications.Domain.Tests.Unit
{
    public class ContractTests
    {
        [Fact]
        public void Test1()
        {
            var cellPhoneNumber = CellPhoneNumber.Create("09120717168").Value;
            var merchant = RealMerchant.Create("firstName", "lastName", cellPhoneNumber, DateTime.Now.AddYears(-30).Date);
            var contract = Contract.Create(merchant: merchant.Value).Value;

            var realMerchant = (RealMerchant)contract.Merchant;

            realMerchant.FirstName.Should().Be(merchant.Value.FirstName);
            realMerchant.LastName.Should().Be(merchant.Value.LastName);
            realMerchant.CellPhoneNumber.Should().Be(merchant.Value.CellPhoneNumber);
            realMerchant.BirthDate.Should().Be(DateTime.Now.AddYears(-30).Date);
        }
    }
}