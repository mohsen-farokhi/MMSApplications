using FluentAssertions;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit;

public class ContractTests
{
    [Fact]
    public void Initial_with_constans_value()
    {
        var contract = new ContractBuilder().Build();
    }
}