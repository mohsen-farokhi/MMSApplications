namespace MMSApplications.Domain.Model.Contract.Events;

public record ChangedToInstall(long ContractId) : 
    StateChanged(ContractId);
