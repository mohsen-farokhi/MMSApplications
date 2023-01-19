using Framework.OutboxProcessor;
using MassTransit;

namespace MMSApplications.OutboxProcessor;

public class MassTransitBus : IMessageBus
{
    private readonly IBus _bus;

    public MassTransitBus(IBus bus)
    {
        _bus = bus;
    }

    public async Task Publish(object eventToPublish)
    {
        await _bus.Publish(eventToPublish);
    }
}
