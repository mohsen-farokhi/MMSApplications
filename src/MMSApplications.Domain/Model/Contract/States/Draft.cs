namespace MMSApplications.Domain.Model.Contract.States;

public class Draft : ContractState
{
    public override bool CanChangeNeedToBeCorrect(Contract contract)
    {
        return true;
    }

    public override bool CanChangeToInitialConfirmation() => true;

}
