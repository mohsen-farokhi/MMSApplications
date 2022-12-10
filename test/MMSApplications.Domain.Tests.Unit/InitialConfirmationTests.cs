using FluentAssertions;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;

namespace MMSApplications.Domain.Tests.Unit;

public class InitialConfirmationTests
{

    [Fact]
    public void Changed_to_initial_confirmation_from_draft()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.State.Should().BeOfType<InitialConfirmation>();
    }

    [Fact]
    public void Changed_to_initial_confirmation_from_need_to_be_correction()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfNeedToBeCorrectionState();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.State.Should().BeOfType<InitialConfirmation>();
    }

    [Fact]
    public void Raised_changed_to_initial_confirmation_event_with_changed_state_to_initial_confirmation()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.InitialConfirmation();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToInitialConfirmation>();
    }
}
