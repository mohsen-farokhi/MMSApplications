using Autofac;
using Framework.OutboxProcessor;

namespace MMSApplications.OutboxProcessor;

public class ProjectionModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<EventTypeResolver>().As<IEventTypeResolver>()
            .SingleInstance();

        builder.RegisterType<MassTransitBus>().As<IMessageBus>()
            .InstancePerLifetimeScope();

        builder.Register(c => new SqlDataStore())
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}
