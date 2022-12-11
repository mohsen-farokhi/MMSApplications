using FluentAssertions;
using MMSApplications.Domain.Model.Contract.Events;
using MMSApplications.Domain.Model.Contract.States;

namespace MMSApplications.Domain.Tests.Unit;

public class NeedToBeCorrectedTests
{
    [Fact]
    public void Changed_to_need_to_correct_from_initial_confirmation_state()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.State.Should().BeOfType<NeedToBeCorrected>();
    }

    [Fact]
    public void Changed_to_need_to_correct_from_draft_state()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfDraft();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.State.Should().BeOfType<NeedToBeCorrected>();
    }

    [Fact]
    public void Changed_to_need_to_correct_from_waiting_for_definition()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfWaitingForTheDefinitionState();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.State.Should().BeOfType<NeedToBeCorrected>();
    }

    [Fact]
    public void Raised_changed_to_need_to_be_correction_event_with_changed_state_to_need_to_be_correction()
    {
        var contractResult =
            new Builders.ContractBuilder()
            .BuildOfComplete();

        var contract = contractResult.Value;

        contract.NeedToBeCorrect();

        contract.GetChanges().Should().HaveCount(1);
        contract.GetChanges()[0].Should().BeOfType<ChangedToNeedBeCorrection>();
    }
}
