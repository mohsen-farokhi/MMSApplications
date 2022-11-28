namespace MMSApplications.Domain.Model.Contract.States;

public class WaitingForTheDefinition : ContractState
{
    public override bool CanChangeNeedToBeCorrect(Contract contract) => true;
}
