using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

public abstract class ContractState
{
    public virtual Result<bool, Error> CanChangeNeedToBeCorrect() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToInitialConfirmation(Contract contract) => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToMarketingConfirmation() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToIsDefined() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToSerialAssignment() => Errors.Contract.StateCannotBeChanged();
    public virtual Result<bool, Error> CanChangeToWaitingForTheDefinition() => Errors.Contract.StateCannotBeChanged();
}
