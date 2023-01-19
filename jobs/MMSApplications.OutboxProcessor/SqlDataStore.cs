using Dapper;
using Framework.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;

namespace MMSApplications.OutboxProcessor;

public class SqlDataStore
{
    private readonly IConfiguration _configuration;

    public SqlDataStore()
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
            ("SELECT * FROM OutboxItems WHERE IsRead = 0 ORDER BY PublishDateTime");
    }

    public async Task MarkAsRead(Guid id)
    {
        using var connection = Connection;

        await connection.ExecuteAsync
            ("UPDATE OutboxItems SET IsRead = 1 WHERE Id = @Id", new
            {
                Id = id,
            });
    }

    public async Task MarkAllAsRead(IEnumerable<Guid> ids)
    {
        using var connection = Connection;

        await connection.ExecuteAsync
            ("UPDATE OutboxItems SET IsRead = 1 WHERE Id IN @Ids", new
            {
                Ids = ids.ToArray(),
            });
    }
}