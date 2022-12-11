using FluentAssertions;
using MMSApplications.Domain.Model.Contract.Events;

namespace MMSApplications.Domain.Tests.Unit;

public class DefinedTests
{
    [Fact]
    public void Raised_changed_to_defined_event_with_changed_state_to_defined()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfWaitingForTheDefinitionState();

        var contract = contractResult.Value;

        contract.DefinitionInSwitch();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToDefinitionInSwitch>();
    }
}
