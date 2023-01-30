namespace NetArchTest.Rules.UnitTests;

public static class Extentions
{
    public static new (bool, string) ShouldOnlyHaveConstructorsWithParameterTypeOn
        (this PredicateList conditions, params Type[] parameters)
    {
        foreach (var type in conditions.GetTypes())
        {
            foreach (var parameter in parameters)
            {
                var hasParam = type
                    .GetConstructors()[0].GetParameters()
                    .Any(p => p.ParameterType.FullName == parameter.FullName);

                if (hasParam == false)
                    return new(false, $"{type.FullName} has not constructors with {parameter.FullName} parameter");
            }
        }

        return new(true, string.Empty);
    }
}
