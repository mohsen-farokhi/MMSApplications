using Framework.Core;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract.Events;

public record StateChanged(long ContractId) : DomainEvent;
