using FluentResults;

namespace Framework.Application
{
    public interface ICommandHandler<T> where T : ICommand
    {
        Task<Result> Handle(T command);
    }

    public interface ICommandHandler<T, TValue> where T : ICommand<TValue>
    {
        Task<Result<TValue>> Handle(T command);
    }
}
