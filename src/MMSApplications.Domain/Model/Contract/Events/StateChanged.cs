using Framework.Core;
using Framework.Domain;

namespace MMSApplications.Domain.Model.Contract.Events;

public class StateChanged : DomainEvent
{
	public StateChanged(long contractId)
	{
        ContractId = contractId;
    }

    public long ContractId { get; private set; }
}
