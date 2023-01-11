using Autofac;
using Framework.Core;
using Framework.Domain;
using Framework.OutboxProcessor;
using MMSApplications.OutboxProcessor.Handlers;

namespace MMSApplications.OutboxProcessor;

public class ProjectionModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AutofacEventBus>().As<IEventBus>().SingleInstance();

        builder.RegisterType<EventTypeResolver>().As<IEventTypeResolver>().SingleInstance();

        builder.Register(c => new MMSApplicationRepository()).InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(ChangedToInitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IDomainEventHandler<>))))
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}
