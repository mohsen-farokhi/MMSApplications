namespace MMSApplications.Domain.Model.Companies;

public class Agent : Party
{
    internal Agent(string name, Company company) : base(name, company.Id)
    {

    }
}