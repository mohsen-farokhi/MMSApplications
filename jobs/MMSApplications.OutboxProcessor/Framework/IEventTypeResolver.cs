using System.Reflection;

namespace MMSApplications.OutboxProcessor.Framework;

public interface IEventTypeResolver
{
    void AddTypesFromAssembly(Assembly assembly);
    Type GetType(string typeName);
}
