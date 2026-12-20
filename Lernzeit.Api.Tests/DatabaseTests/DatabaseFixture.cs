using Dapper;
using Lernzeit.Api.Tests.Helpers;
using MySqlConnector;
using Testcontainers.MariaDb;

namespace Lernzeit.Api.Tests.DatabaseTests;

public class DatabaseFixture : IAsyncLifetime
{
    private readonly MariaDbContainer _database = new MariaDbBuilder("mariadb:12.3")
        .WithDatabase("lernzeit")
        .WithUsername("lernzeit")
        .WithPassword("lernzeit-test")
        .Build();

    public LernzeitApiFactory Factory { get; private set; } = null!;

    public string ConnectionString => _database.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _database.StartAsync();
        await ApplySchemaScriptsAsync();
        Factory = new LernzeitApiFactory { ConnectionString = ConnectionString };
    }
    
    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await _database.StopAsync();
    }

    public async Task ResetAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();
        var tables = await connection.QueryAsync<string>("SELECT table_name FROM information_schema.tables WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE'");
        
        await connection.ExecuteAsync("SET FOREIGN_KEY_CHECKS = 0");
        foreach (var table in tables)
        {
            await connection.ExecuteAsync($"DELETE FROM `{table}`");
        }
        await connection.ExecuteAsync("SET FOREIGN_KEY_CHECKS = 1");
    }
    
    private async Task ApplySchemaScriptsAsync()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "database");
        var scripts = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.sql").Order().ToArray() : [];
        if (scripts.Length == 0)
        {
            throw new InvalidOperationException($"No schema scripts found in {folder}. They are copied there from database/changes");
        }
        
        await using var connection = new MySqlConnection(ConnectionString + ";AllowUserVariables=True");
        await connection.OpenAsync();
        foreach (var script in scripts)
        {
            await using var command = new MySqlCommand(await File.ReadAllTextAsync(script), connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}