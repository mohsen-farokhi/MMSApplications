using FluentAssertions;
using FluentResults;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit.ContractStates;

public class Tests_of_state_transitions_in_waiting_for_the_definition
{
    private Contract _contractForValidTransition;

    private static Contract _contractForInvalidTransition =
        new ContractBuilder().BuildOfWaitingForTheDefinitionState().Value;

    public Tests_of_state_transitions_in_waiting_for_the_definition()
    {
        _contractForValidTransition = 
            new ContractBuilder().BuildOfWaitingForTheDefinitionState().Value;

        _contractForInvalidTransition =
            new ContractBuilder().BuildOfWaitingForTheDefinitionState().Value;
    }

    public static IEnumerable<object[]> ValidTransitions =>
        new List<object[]>
        {
            new object[] { new Action<Contract>(c => c.DefinitionInSwitch()), typeof(Defined) },
            new object[] { new Action<Contract>(c => c.NeedToBeCorrect()), typeof(NeedToBeCorrected) },
        };

    public static IEnumerable<object[]> InvalidTransitions =>
       new List<object[]>
       {
            new object[] { new Func<Result<bool>>(_contractForInvalidTransition.Install) },
            new object[] { new Func<Result<bool>>(_contractForInvalidTransition.InitialConfirmation) },
            new object[] { new Func<Result<bool>>(_contractForInvalidTransition.SerialAssignment) },
            new object[] { new Func<Result<bool>>(_contractForInvalidTransition.WaitingForTheDefinition) },
       };

    [Theory]
    [MemberData(nameof(ValidTransitions))]
    public void Should_transit_to_valid_state_successfully
        (Action<Contract> trigger, Type expectedState)
    {
        trigger.Invoke(_contractForValidTransition);
        _contractForValidTransition.State.Should().BeOfType(expectedState);
    }

    [Theory]
    [MemberData(nameof(InvalidTransitions))]
    public void An_error_should_be_returned_when_transit_to_invalid_state
        (Func<Result<bool>> trigger)
    {
        var result = trigger.Invoke();

        var expected = Errors.Contract.StateCannotBeChanged().Errors.First();

        result.HasError(c => c.Message == expected.Message).Should().BeTrue();

        _contractForInvalidTransition.State.Should().BeOfType(typeof(WaitingForTheDefinition));
    }
}
