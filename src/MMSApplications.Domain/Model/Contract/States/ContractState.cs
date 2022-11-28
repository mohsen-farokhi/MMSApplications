using CSharpFunctionalExtensions;

namespace MMSApplications.Domain.Model.Contract.States;

public abstract class ContractState
{
    public virtual Result CanChangeNeedToBeCorrect() => Result.Failure("state cannot be changed");
    public virtual Result CanChangeToInitialConfirmation(Contract contract) => Result.Failure("state cannot be changed");
    public virtual Result CanChangeToMarketingConfirmation() => Result.Failure("state cannot be changed");
    public virtual Result CanChangeToIsDefined() => Result.Failure("state cannot be changed");
    public virtual Result CanChangeToSerialAssignment() => Result.Failure("state cannot be changed");
}
