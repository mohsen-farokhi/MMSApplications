using Autofac;
using Framework.Core;
using Framework.OutboxProcessor;
using MMSApplications.Application.EventHandlers.IntegrationEventHandlers;

namespace MMSApplications.OutboxProcessor;

public class ProjectionModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AutofacEventBus>().As<IEventBus>().SingleInstance();

        builder.RegisterType<EventTypeResolver>().As<IEventTypeResolver>().SingleInstance();

        builder.Register(c => new SqlDataStore()).InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(ChangedToInitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IIntegrationEventHandler<>))))
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}
