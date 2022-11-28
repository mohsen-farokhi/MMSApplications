namespace MMSApplications.Domain.Model.Contract.States;

public abstract class ContractState
{
    public virtual bool CanChangeNeedToBeCorrect(Contract contract) => false;
    public virtual bool CanChangeToInitialConfirmation() => false;
}
