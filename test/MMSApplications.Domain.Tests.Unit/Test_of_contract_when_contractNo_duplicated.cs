using FluentAssertions;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class Test_of_contract_when_contractNo_duplicated
{
    [Fact]
    public void Contract_with_a_duplicate_number_must_have_a_duplicate_contractNo_error()
    {
        var contractResult = 
            new ContractBuilder()
            .WithDuplicateContractNo()
            .BuildOfDraft();

        var error = contractResult.Error.FirstOrDefault
            (c => c.Code == Errors.Contract.ContractNoWasDuplicated().Code);

        error.Should().NotBeNull();
    }
}
