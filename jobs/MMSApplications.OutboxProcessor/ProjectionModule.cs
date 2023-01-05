using Autofac;
using Framework.Application;
using MMSApplications.Application.Contracts.IntegrationEvents;
using MMSApplications.OutboxProcessor.Framework;
using MMSApplications.OutboxProcessor.Handlers;

namespace MMSApplications.OutboxProcessor;

public class ProjectionModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AutofacEventBus>().As<IIntegrationEventBus>().SingleInstance();

        builder.RegisterType<EventTypeResolver>().As<IEventTypeResolver>().SingleInstance();

        builder.Register(c => new MMSApplicationRepository()).InstancePerLifetimeScope();

        builder.RegisterType<ContractIntegrationEventMapper>().As<IContractIntegrationEventMapper>().SingleInstance();

        builder.RegisterAssemblyTypes(typeof(ChangedToInitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IIntegrationEventHandler<>))))
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}
