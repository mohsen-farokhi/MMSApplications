namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToNeedBeCorrection(long ContractId) : 
    StateChanged(ContractId);
