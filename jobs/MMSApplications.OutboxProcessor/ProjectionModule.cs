using Autofac;
using Framework.Application;
using Framework.Core;
using Framework.OutboxProcessor;
using MMSApplications.Application;
using MMSApplications.Application.EventHandlers.IntegrationEventHandlers;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Services;
using MMSApplications.Infrastructure.ACL;
using MMSApplications.Infrastructure.Persistence;

namespace MMSApplications.OutboxProcessor;

public class ProjectionModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AutofacEventBus>().As<IEventBus>().SingleInstance();

        builder.RegisterType<EventTypeResolver>().As<IEventTypeResolver>().SingleInstance();

        builder.Register(c => new SqlDataStore()).InstancePerLifetimeScope();

        builder.RegisterType<CellPhoneNumberChecker>().As<ICellPhoneNumberChecker>()
            .InstancePerLifetimeScope();

        builder.RegisterType<AutofacCommandBus>().As<ICommandBus>()
            .SingleInstance();

        builder.RegisterAssemblyTypes(typeof(VerifyCellPhoneNumberHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(ICommandHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(typeof(CheckCellPhoneNumberHandler).Assembly)
            .As(type => type.GetInterfaces()
                .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(IIntegrationEventHandler<>))))
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractRepository>().As<IContractRepository>()
            .InstancePerLifetimeScope();

        base.Load(builder);
    }
}
