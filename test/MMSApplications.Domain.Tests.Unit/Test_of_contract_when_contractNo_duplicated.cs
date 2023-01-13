using FluentAssertions;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class Test_of_contract_when_contractNo_duplicated
{
    [Fact]
    public void Contract_with_a_duplicate_number_must_have_a_duplicate_contractNo_error()
    {
        var result = 
            new ContractBuilder()
            .WithDuplicateContractNo()
        .BuildOfDraft();

        var expected = Errors.General.Repetitive("contractNo").Errors.First();

        result.HasError(c => c.Message == expected.Message).Should().BeTrue();
    }
}
