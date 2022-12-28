using Autofac;
using Framework.Application;
using MediatR;
using MediatR.Extensions.Autofac.DependencyInjection;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using MMSApplications.Application;
using MMSApplications.Application.EventHandlers;
using MMSApplications.Application.Services;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.Builders;
using MMSApplications.Domain.Model.Contract.Events;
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
                .AsClosedTypesOf(typeof(INotificationHandler<>));

        builder.RegisterMediatR(MediatRConfigurationBuilder
            .Create(typeof(ChangedToInitialConfirmation).Assembly)
            .WithAllOpenGenericHandlerTypesRegistered()
            .Build());

        builder.RegisterType<ContractIntegrationEventMapper>()
                   .AsImplementedInterfaces()
                   .SingleInstance();

        builder.RegisterType<ContractBuilder>().InstancePerLifetimeScope();

        builder.RegisterType<AutofacCommandBus>().As<ICommandBus>()
            .SingleInstance();

        //builder.RegisterAssemblyTypes(typeof(ContractNoChecker).Assembly).As(type => type.GetInterfaces())
        //    .InstancePerLifetimeScope();

        builder.RegisterType<ContractNoChecker>().As<IContractNoChecker>()
            .InstancePerLifetimeScope();

        builder.RegisterType<ContractRepository>().As<IContractRepository>()
            .InstancePerLifetimeScope();
    }
}