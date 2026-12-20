namespace Lernzeit.Api.Tests.DatabaseTests;

/// <summary>
/// Groups all database tests, so they share one container and run one after another.
/// </summary>
[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}