using System.Collections.Concurrent;

namespace MMSApplications.Domain.Model.Contract.States;

public class ContractStateFactory
{
    private static readonly ConcurrentDictionary
        <string, ContractState> _cachedStates = new();

    public static ContractState Create<T>()
        where T : ContractState, new()
    {
        var name = typeof(T).Name.ToLower();

        if (_cachedStates.ContainsKey(name))
            return _cachedStates[name];

        var state = new T();

        _cachedStates.TryAdd(name, state);

        return state;
    }
}
