using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace Lernzeit.Api.HealthChecks;

/// <summary>
/// Checks whether the database answers. Used by the /health endpoint.
/// </summary>
/// <param name="dataSource">Provides the connections to the database.</param>
public class DatabaseHealthCheck(MySqlDataSource dataSource): IHealthCheck
{
    /// <summary>
    /// Opens a connection to the database and sends a ping.
    /// </summary>
    /// <param name="context">Information about the running health check.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>Healthy if the database answers, otherwise Unhealthy.</returns>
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