namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToInitialConfirmation(long ContractId) : 
    StateChanged(ContractId);