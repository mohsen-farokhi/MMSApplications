using Framework.Domain;

namespace MMSApplications.Domain.Model.Companies;

public class PartyId : ValueObject
{
    public long Id { get; private set; }
    public PartyId(long id)
    {
        Id = id;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return this.Id;
    }
}