using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MMSApplications.Infrastructure.Persistence;

namespace MMSApplications.OutboxProcessor;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .UseServiceProviderFactory(new AutofacServiceProviderFactory())
            .ConfigureContainer<ContainerBuilder>(a =>
            {
                a.RegisterModule<ProjectionModule>();
            })
            .ConfigureServices((hostContext, services) =>
            {
                services.AddHostedService<Worker>();

                services.AddDbContext<DatabaseContext>(options =>
                {
                    IConfiguration configuration = hostContext.Configuration;
                    var connectionString = hostContext.Configuration.GetConnectionString("ConnectionString");
                    options.UseSqlServer(connectionString);
                });
            });
}
