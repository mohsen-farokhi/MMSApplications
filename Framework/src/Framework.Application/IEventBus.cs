using Framework.Core;
using Framework.Domain;

namespace Framework.Application
{
    public interface IEventBus
    {
        Task Publish<T>(T @event) where T : IEvent;
    }
}