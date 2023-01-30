using FluentAssertions;
using FluentResults;
using Framework.Application;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Interface.RestApi;
using System.Reflection;

namespace NetArchTest.Rules.UnitTests;

public class ControllerConditionTests
{
    [Fact]
    public void Inherit_MatchesFound_ClassesSelected()
    {
        var result = Types
            .InAssembly(Assembly.GetAssembly(typeof(ContractsController)))
            .That()
            .HaveNameEndingWith("Controller")
            .Should()
            .Inherit(typeof(ControllerBase))
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void ShouldOnlyHaveDependenciesOn_ICommandBus()
    {
        var result = Types
            .InAssembly(Assembly.GetAssembly(typeof(ContractsController)))
            .That()
            .HaveNameEndingWith("Controller")
            .And()
            .DoNotHaveNameEndingWith("QueryController")
            .ShouldOnlyHaveConstructorsWithParameterTypeOn(typeof(ICommandBus));

        result.Item1.Should().BeTrue(because: result.Item2);
    }
}