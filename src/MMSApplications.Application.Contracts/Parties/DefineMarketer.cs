using Framework.Application;

namespace MMSApplications.Application.Contracts.Parties;

public class DefineMarketer : ICommand
{
    public string Name { get; set; }
}

public class DefineAgent : ICommand
{
    public string Name { get; set; }
}