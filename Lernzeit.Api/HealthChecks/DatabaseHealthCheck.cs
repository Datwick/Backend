using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace Lernzeit.Api.HealthChecks;

public class DatabaseHealthCheck(MySqlDataSource dataSource): IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            return await connection.PingAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Database did not answer");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Database not reachable", exception);
        }
    }
}