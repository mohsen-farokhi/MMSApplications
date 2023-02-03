using Autofac;
using Framework.Application;
using Framework.Core;
using MMSApplications.Application;
using MMSApplications.Application.Contracts;
using MMSApplications.Application.EventHandlers.DomainEventHandlers;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.Builders;
using MMSApplications.Domain.Services;
using MMSApplications.Infrastructure.ACL;
using MMSApplications.Infrastructure.Persistence;

namespace MMSApplications.Infrastructure.Config;

public class MMSApplicationsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(InitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(ICommandHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(PlaceContractHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(ICommandHandler<,>))))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(ChangedToInitialConfirmationHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IDomainEventHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractBuilder>().InstancePerLifetimeScope();

        builder.RegisterType<AutofacCommandBus>().As<ICommandBus>()
            .SingleInstance();

        builder.RegisterType<AutofacEventBus>().As<IEventBus>()
            .SingleInstance();

        //builder.RegisterAssemblyTypes(typeof(ContractNoChecker).Assembly).As(type => type.GetInterfaces())
        //    .InstancePerLifetimeScope();

        builder.RegisterType<ContractNoChecker>().As<IContractNoChecker>()
            .InstancePerLifetimeScope();

        builder.RegisterType<CellPhoneNumberChecker>().As<ICellPhoneNumberChecker>()
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractRepository>().As<IContractRepository>()
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractQueryRepository>().As<IContractQueryRepository>()
            .InstancePerLifetimeScope();
    }
}