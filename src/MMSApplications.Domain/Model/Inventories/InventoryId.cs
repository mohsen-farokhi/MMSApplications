using Framework.Domain;

namespace MMSApplications.Domain.Model.Inventories;

public class InventoryId : ValueObject
{
    public long Id { get; private set; }
    public InventoryId(long id)
    {
        Id = id;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return this.Id;
    }
}