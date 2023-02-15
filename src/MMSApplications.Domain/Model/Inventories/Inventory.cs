using Framework.Domain;
using MMSApplications.Domain.Model.Companies;

namespace MMSApplications.Domain.Model.Inventories;

public class Inventory : AggregateRoot<InventoryId>
{
    public string  Name { get; private set; }
    public Owner Owner { get; private set; }
    public InventoryId ParentId { get; private set; }
    public static Inventory RootInventory(string name, Owner owner)
    {
        return new Inventory()
        {
            Name = name,
            Owner = owner,
            ParentId = null,
            Id = new InventoryId(owner.Id)
        };
    }
    public static Inventory SubInventory(string name, Owner owner, InventoryId parentInventory)
    {
        return new Inventory()
        {
            Name = name,
            Owner = owner,
            ParentId = parentInventory,
            Id = new InventoryId(owner.Id)
        };
    }
}