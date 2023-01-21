using FluentAssertions;
using Framework.Application;
using MMSApplications.Interface.RestApi;
using System.Reflection;

namespace NetArchTest.Rules.UnitTests;

public class ControllerConditionTests
{
    [Fact]
    public void Inherit_MatchesFound_ClassesSelected()
    {
        var result =
            Types
            .InAssembly(Assembly.GetAssembly(typeof(ContractsController)))
            .That()
            .HaveNameEndingWith("Controller")
            .Should()
            .Inherit(typeof(ControllerBase))
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void HaveDependenciesOn_ICommandBus()
    {
        var result =
            Types
            .InAssembly(Assembly.GetAssembly(typeof(ContractsController)))
            .That()
            .DoNotHaveNameEndingWith("QueryController")
            .And()
            .HaveNameEndingWith("Controller")
            .Should()
            .HaveDependencyOn(typeof(ICommandBus).FullName)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Test()
    {
        var result =
            Types
            .InAssembly(Assembly.GetAssembly(typeof(ContractsController)))
            .That()
            .HaveNameEndingWith("Controller")
            .Should()
            .()
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}