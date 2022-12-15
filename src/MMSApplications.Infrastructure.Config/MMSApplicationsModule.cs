using Autofac;
using Framework.Application;
using MMSApplications.Domain.Model.Contract;
using MMSApplications.Domain.Model.Contract.Builders;
using MMSApplications.Infrastructure.Persistence;

namespace MMSApplications.Infrastructure.Config;

public class MMSApplicationsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        //builder.RegisterAssemblyTypes(typeof(Handlers).Assembly)
        //    .As(type => type.GetInterfaces()
        //        .Where(interfaceType => interfaceType.IsClosedTypeOf(typeof(ICommandHandler<>))))
        //    .InstancePerLifetimeScope();

        builder.RegisterType<ContractBuilder>().InstancePerLifetimeScope();

        builder.RegisterType<AutofacCommandBus>().As<ICommandBus>()
            .SingleInstance();

        builder.RegisterType<ContractRepository>().As<IContractRepository>()
            .InstancePerLifetimeScope();
    }
}