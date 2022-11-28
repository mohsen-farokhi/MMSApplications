using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

public abstract class ContractState
{
    public virtual bool CanChangeNeedToBeCorrect(Contract contract) => false;
    public virtual Result CanChangeToInitialConfirmation(Contract contract) => Result.Failure("");
}
