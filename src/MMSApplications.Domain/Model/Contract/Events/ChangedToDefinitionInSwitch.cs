namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToDefinitionInSwitch(long ContractId) : 
    StateChanged(ContractId);
