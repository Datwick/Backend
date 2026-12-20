using Dapper;
using Lernzeit.Api.Models;
using MySqlConnector;

namespace Lernzeit.Api.Repositories;

/// <summary>
/// Reads school classes from the database.
/// </summary>
/// <param name="dataSource">Provides the connections to the database.</param>
public class ClassRepository(MySqlDataSource dataSource)
{
    /// <summary>
    /// Loads all classes ordered by name.
    /// </summary>
    /// <returns>The classes, or an empty list if there are none.</returns>
    public async Task<IEnumerable<SchoolClass>> GetAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QueryAsync<SchoolClass>("SELECT id, name, grade FROM class order by name"); //only a short test, will be improved in the future!
    }
}