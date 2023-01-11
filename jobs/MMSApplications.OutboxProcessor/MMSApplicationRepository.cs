using Dapper;
using Framework.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace MMSApplications.OutboxProcessor;

public class MMSApplicationRepository
{
    private readonly IConfiguration _configuration;

    public MMSApplicationRepository()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();
    }

    private IDbConnection Connection => new SqlConnection
        (_configuration.GetConnectionString("ConnectionString"));

    public async Task<IEnumerable<OutboxItem>> GetIntegrationEvents()
    {
        using var connection = Connection;

        return await connection.QueryAsync<OutboxItem>
            ("SELECT * FROM OutboxIntegrationEvents WHERE IsRead = 0");
    }
}