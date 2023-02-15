namespace MMSApplications.Domain.Model.Companies;

public class Company : Party
{
    public Company(string name) : base(name, null)
    {
    }

    public Agent AddAgent(string name)
    {
        return new Agent(name, this);
    }
    public Marketer AddMarketer(string name)
    {
        return new Marketer(name, this);
    }
}