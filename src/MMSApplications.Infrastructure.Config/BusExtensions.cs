using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

namespace MMSApplications.Infrastructure.Config;

public static class BusExtensions
{
    public static void AddMassTransitConsumers(this IServiceCollection services, BusConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<CheckCellPhoneNumberHandler>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.ReceiveEndpoint("mms-created-event", e =>
                {
                    e.ConfigureConsumer<CheckCellPhoneNumberHandler>(context);
                });
                cfg.Host(configuration.RabbitMqConnection);
            });
        });

        services.AddMassTransitHostedService();
    }
}
    
public class BusConfiguration
{
    public string RabbitMqConnection { get; set; }
}
