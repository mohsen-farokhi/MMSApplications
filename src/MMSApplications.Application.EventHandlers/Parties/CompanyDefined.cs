using Framework.Core;
using MMSApplications.Domain.Model.Inventories;

namespace MMSApplications.Application.EventHandlers.Parties;

public class DefineInventoryForParty : IIntegrationEventHandler<PartyDefined>
{
    public Task Handle(PartyDefined @event, CancellationToken cancellationToken = default)
    {
        var owner = new Owner(@event.PartyId);
        Inventory inventory = null;

        if (@event.ParentPartyId == null)
            inventory = Inventory.RootInventory(@event.Name, owner);
        else
            inventory = Inventory.SubInventory(@event.Name, owner, new InventoryId(@event.ParentPartyId.Value));

        AddInventoryToRepository(inventory);

        return Task.CompletedTask;
    }

    private void AddInventoryToRepository(Inventory inventory)
    {
        throw new NotImplementedException();
    }
}

