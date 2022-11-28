namespace MMSApplications.Domain.Model.Contract.States;

public class InitialConfirmation : ContractState
{
    public override bool CanChangeNeedToBeCorrect(Contract contract) => true;
}
