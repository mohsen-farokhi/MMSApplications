using Framework.Domain;

namespace MMSApplications.Domain.Model.Inventories;

public class Owner : ValueObject
{
    public long Id { get; private set; }
    public Owner(long id)
    {
        Id = id;
    }
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return this.Id;
    }
}