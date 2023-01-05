using Autofac;
using Framework.Application;
using MMSApplications.Application;
using MMSApplications.Application.Contracts.IntegrationEvents;
using MMSApplications.Application.EventHandlers;
using MMSApplications.Application.Services;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.Builders;
using MMSApplications.Domain.Services;
using MMSApplications.Infrastructure.Persistence;

namespace MMSApplications.Infrastructure.Config;

public class MMSApplicationsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(PlaceContractHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(ICommandHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(ChangedToInitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IEventHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractIntegrationEventMapper>()
            .AsImplementedInterfaces()
            .SingleInstance();

        builder.RegisterType<ContractBuilder>().InstancePerLifetimeScope();

        builder.RegisterType<AutofacCommandBus>().As<ICommandBus>()
            .SingleInstance();

        builder.RegisterType<AutofacEventBus>().As<IEventBus>()
            .SingleInstance();

        //builder.RegisterAssemblyTypes(typeof(ContractNoChecker).Assembly).As(type => type.GetInterfaces())
        //    .InstancePerLifetimeScope();

        builder.RegisterType<ContractNoChecker>().As<IContractNoChecker>()
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractRepository>().As<IContractRepository>()
            .InstancePerLifetimeScope();
    }
}