using FluentResults;

namespace Framework.Application
{
    public interface ICommandBus
    {
        Task<Result> Dispatch<T>(T command) where T : ICommand;

        Task<Result<TValue>> Dispatch<TCommand, TValue>
            (TCommand command) where TCommand : ICommand<TValue>;
    }
}