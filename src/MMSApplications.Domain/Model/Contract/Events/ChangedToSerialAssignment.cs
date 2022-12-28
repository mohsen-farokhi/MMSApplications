namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToSerialAssignment(long ContractId) : 
    StateChanged(ContractId);
