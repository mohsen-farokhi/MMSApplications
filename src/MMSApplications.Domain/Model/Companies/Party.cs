using Framework.Domain;

namespace MMSApplications.Domain.Model.Companies;

public abstract class Party : AggregateRoot<PartyId>
{
    public string Name { get; private set; }
    public bool IsEnable { get; private set; }
    public PartyId ParentId { get; private set; }
    protected Party(string name, PartyId parentId)
    {
        Name = name;
        ParentId = parentId;
        this.IsEnable = true;
    }
}