namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToNeedToBeCorrection(long ContractId) : 
    StateChanged(ContractId);
