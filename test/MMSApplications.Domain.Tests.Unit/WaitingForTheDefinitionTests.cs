using FluentAssertions;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;

namespace MMSApplications.Domain.Tests.Unit;

public class WaitingForTheDefinitionTests
{
    [Fact]
    public void Changed_to_waiting_for_the_definition_from_initial_confirmation()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.WaitingForTheDefinition();

        contract.State.Should().BeOfType<WaitingForTheDefinition>();
    }

    [Fact]
    public void Raised_changed_waiting_for_the_definition_event_with_changed_state_to_waiting_for_the_definition()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.WaitingForTheDefinition();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToWaitingForTheDefinition>();
    }
}
