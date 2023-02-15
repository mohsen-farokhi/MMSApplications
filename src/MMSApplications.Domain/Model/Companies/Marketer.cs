namespace MMSApplications.Domain.Model.Companies;

public class Marketer : Party
{
    public Marketer(string name, Party parent) : base(name, parent.Id)
    {
        if (parent is Marketer) throw new Exception("");
    }

}

