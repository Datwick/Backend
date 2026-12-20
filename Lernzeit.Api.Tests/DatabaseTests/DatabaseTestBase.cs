using Lernzeit.Api.Tests.Helpers;

namespace Lernzeit.Api.Tests.DatabaseTests;

/// <summary>
/// Base class for all database tests. Empties all tables before each test.
/// </summary>
/// <param name="database">The shared database container.</param>
public class DatabaseTestBase(DatabaseFixture database) : IAsyncLifetime
{
    protected LernzeitApiFactory Factory => database.Factory;
    protected string ConnectionString => database.ConnectionString;

    /// <summary>
    /// Empties all tables before the test runs.
    /// </summary>
    public Task InitializeAsync() => database.ResetAsync();

    /// <summary>
    /// Does nothing, there is nothing to clean up after a test.
    /// </summary>
    public Task DisposeAsync() => Task.CompletedTask;
}