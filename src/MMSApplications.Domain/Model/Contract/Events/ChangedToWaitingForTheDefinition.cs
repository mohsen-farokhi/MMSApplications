namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToWaitingForTheDefinition(long ContractId) : 
    StateChanged(ContractId);
