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

    public static ContractState GetByValue(int value)
    {
        switch (value)
        {
            case 1:
                return Create<Draft>();
            case 2:
                return Create<NeedToBeCorrected>();
            case 3:
                return Create<InitialConfirmation>();
            case 4:
                return Create<WaitingForTheDefinition>();
            case 5:
                return Create<Defined>();
            case 6:
                return Create<SerialAssignment>();
            case 7:
                return Create<Installed>();
            default:
                throw new NotImplementedException("The state has not implemented");
        }
    }
}
