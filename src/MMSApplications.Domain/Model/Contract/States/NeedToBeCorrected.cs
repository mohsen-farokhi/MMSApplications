namespace MMSApplications.Domain.Model.Contract.States;

public class NeedToBeCorrected : ContractState
{
    public override bool CanChangeToInitialConfirmation() => true;
}
