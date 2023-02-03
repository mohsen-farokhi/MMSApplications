using MMSApplications.Infrastructure.Config;
using ServiceHost.Conventions;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MMSApplications.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var busConfig = builder.Configuration.GetSection("BusConfiguration").Get<BusConfiguration>();

builder.Services.AddControllers
    (c => c.Conventions.Add(new CqsModelConvention()))
    .AddApplicationPart(typeof(MMSApplications.Interface.RestApi.ContractsController).Assembly);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(builder =>
    {
        builder.RegisterModule(new MMSApplicationsModule());
    });

builder.Services.AddDbContext<DatabaseContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ConnectionString");
    options.UseSqlServer(connectionString);
});

builder.Services.AddDbContext<QueryDatabaseContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ConnectionString");
    options.UseSqlServer(connectionString);
    options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

builder.Services.AddMassTransitConsumers(busConfig);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
