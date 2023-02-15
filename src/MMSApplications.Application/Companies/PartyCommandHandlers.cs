using FluentResults;
using Framework.Application;
using MMSApplications.Application.Contracts.Parties;
using MMSApplications.Domain.Model.Companies;

namespace MMSApplications.Application.Companies;

public class PartyCommandHandlers : ICommandHandler<DefineAgent>,
                                    ICommandHandler<DefineMarketer>
{
    public Task<Result> Handle(DefineAgent command)
    {
        var partyId = GetPartyFromClaim();
        var company = FindCompany(partyId);
        var agent = company.AddAgent(command.Name);
        AddToRepository(agent);
        return Task.FromResult(Result.Ok());
    }
    public Task<Result> Handle(DefineMarketer command)
    {
        var partyId = GetPartyFromClaim();
        var party = FindParty(partyId);
        var marketer = new Marketer(command.Name, party);
        AddToRepository(marketer);
        return Task.FromResult(Result.Ok());
    }

    private Party FindParty(PartyId partyId)
    {
        throw new NotImplementedException();
    }
    private void AddToRepository(Party agent)
    {
        throw new NotImplementedException();
    }
    private Company FindCompany(PartyId partyId)
    {
        throw new NotImplementedException();
    }
    private PartyId GetPartyFromClaim()
    {
        throw new NotImplementedException();
    }

    
}