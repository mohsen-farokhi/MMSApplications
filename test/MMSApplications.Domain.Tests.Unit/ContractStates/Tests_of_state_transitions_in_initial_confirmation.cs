using CSharpFunctionalExtensions;
using FluentAssertions;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.States;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit.ContractStates;

public class Tests_of_state_transitions_in_initial_confirmation
{
    private Contract _contractForValidTransition;

    private static Contract _contractForInvalidTransition =
        new ContractBuilder().BuildOfInitialComfirmation().Value;

    public Tests_of_state_transitions_in_initial_confirmation()
    {
        _contractForValidTransition = 
            new ContractBuilder().BuildOfInitialComfirmation().Value;

        _contractForInvalidTransition = 
            new ContractBuilder().BuildOfInitialComfirmation().Value;
    }

    public static IEnumerable<object[]> ValidTransitions =>
        new List<object[]>
        {
            new object[] { new Action<Contract>(c => c.NeedToBeCorrect()), typeof(NeedToBeCorrected) },
            new object[] { new Action<Contract>(c => c.WaitingForTheDefinition()), typeof(WaitingForTheDefinition) },
        };

    public static IEnumerable<object[]> InvalidTransitions =>
       new List<object[]>
       {
            new object[] { new Func<Result<bool,Error>>(_contractForInvalidTransition.Install) },
            new object[] { new Func<Result<bool,Error>>(_contractForInvalidTransition.DefinitionInSwitch) },
            new object[] { new Func<Result<bool,Error>>(_contractForInvalidTransition.SerialAssignment) },
            new object[] { new Func<Result<bool,Error>>(_contractForInvalidTransition.InitialConfirmation) },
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
        (Func<Result<bool, Error>> trigger)
    {
        var result = trigger.Invoke();

        result.Error.Should().Be(Errors.Contract.StateCannotBeChanged());
        _contractForInvalidTransition.State.Should().BeOfType(typeof(InitialConfirmation));
    }
}