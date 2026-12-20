using Lernzeit.Api.Tests.Helpers;

namespace Lernzeit.Api.Tests.DatabaseTests;

public class DatabaseTestBase(DatabaseFixture database) : IAsyncLifetime
{
    protected LernzeitApiFactory Factory => database.Factory;
    protected String ConnectionString => database.ConnectionString;

    public Task InitializeAsync() => database.ResetAsync();
    public Task DisposeAsync() => Task.CompletedTask;
}