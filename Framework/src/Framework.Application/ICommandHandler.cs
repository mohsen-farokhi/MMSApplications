using FluentResults;

namespace Framework.Application
{
    public interface ICommandHandler<T> where T : ICommand
    {
        Task<Result> Handle(T command);
    }
}
