using FluentAssertions;
using MMSApplications.Domain.Model.Contract;
using System.Reflection;

namespace NetArchTest.Rules.UnitTests;

public class ProjectDependencyTests
{
    [Fact]
    public void DomainShouldHasNotDependencyOn()
    {
        var result = Types
            .InAssembly(Assembly.GetAssembly(typeof(Contract)))
            .That()
            .HaveDependencyOnAny
            (
                Constants.InfrastructureConfig,
                Constants.Infrastructure_ACL,
                Constants.InfrastructureConfig,
                Constants.ApplicationContracts,
                Constants.Application,
                Constants.ApplicationEventHandlers,
                Constants.FrameworkApplication
            ).GetTypes();

        result.Count().Should().Be(0);
    }

    [Fact]
    public void DomainShouldHasDependencyOnDomainContracts()
    {
        var result = Types
            .InAssembly(Assembly.GetAssembly(typeof(Contract)))
            .That()
            .HaveDependencyOnAny(Constants.DomainContracts)
            .GetTypes();

        result.Count().Should().BeGreaterThan(0);
    }
}
