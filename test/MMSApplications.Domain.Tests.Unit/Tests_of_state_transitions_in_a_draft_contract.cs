using CSharpFunctionalExtensions;
using FluentAssertions;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class Tests_of_state_transitions_in_a_draft_contract
{
    private Contract _contract;
    static Func<bool,Error> changeResult;
    public Tests_of_state_transitions_in_a_draft_contract()
    {
        _contract = new ContractBuilder().BuildOfDraft().Value;
    }

    public static IEnumerable<object[]> ValidTransitions =>
        new List<object[]>
        {
            new object[] { new Action<Contract>(c => c.NeedToBeCorrect()), typeof(NeedToBeCorrected) },
            new object[] { new Action<Contract>(c => c.InitialConfirmation()), typeof(InitialConfirmation) },
        };

    public static IEnumerable<object[]> InvalidTransitions =>
        new List<object[]>
        {
            new object[] { new Action<Contract>(c => c.WaitingForTheDefinition()) },
            new object[] { new Action<Contract>(c => c.DefinitionInSwitch()) },
            new object[] { new Action<Contract>(c => c.SerialAssignment()) },
            new object[] { new Action<Contract>(c => c.Install()) },
        };

    [Theory]
    [MemberData(nameof(ValidTransitions))]
    public void Should_transit_to_valid_state_successfully
        (Action<Contract> trigger, Type expectedState)
    {
        trigger.Invoke(_contract);
        _contract.State.Should().BeOfType(expectedState);
    }

    [Theory]
    [MemberData(nameof(InvalidTransitions))]
    public void Invalid_Transitions
        (Action<Contract> trigger)
    {
        trigger.Invoke(_contract);
        _contract.State.Should().BeOfType(typeof(Draft));
    }
}