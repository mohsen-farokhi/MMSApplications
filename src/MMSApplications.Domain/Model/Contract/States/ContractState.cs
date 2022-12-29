using CSharpFunctionalExtensions;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract.States;

public class ContractState : Enumeration
{
    #region Constant(s)
    public const int MaxLength = 50;
    #endregion /Constant(s)

    public static readonly ContractState Draft =
        new(value: 1, name: nameof(Draft));

    public static readonly ContractState NeedToBeCorrected =
        new(value: 2, name: nameof(NeedToBeCorrected));

    public static readonly ContractState InitialConfirmation =
        new(value: 3, name: nameof(InitialConfirmation));

    public static readonly ContractState WaitingForTheDefinition =
        new(value: 4, name: nameof(WaitingForTheDefinition));

    public static readonly ContractState Defined =
        new(value: 5, name: nameof(Defined));

    public static readonly ContractState SerialAssignment =
       new(value: 6, name: nameof(SerialAssignment));

    public static readonly ContractState Installed =
       new(value: 7, name: nameof(Installed));

    protected ContractState()
    {
    }

    public ContractState(int value, string name) : base(value, name)
    {
    }

    public static ContractState GetByValue(int? value)
    {
        // TODO: add invariants
        var contractState =
            FromValue<ContractState>(value.Value);

        return contractState;
    }
    public virtual Result<bool, Error> CanChangeNeedToBeCorrect() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToInitialConfirmation() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToMarketingConfirmation() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToIsDefined() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToSerialAssignment() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToWaitingForTheDefinition() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToInstall() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToDefinitionInSwitch() => Errors.Contract.StateCannotBeChanged();
}

