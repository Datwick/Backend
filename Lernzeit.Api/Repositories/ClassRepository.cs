using Dapper;
using Lernzeit.Api.Models;
using MySqlConnector;

namespace Lernzeit.Api.Repositories;

public class ClassRepository(MySqlDataSource dataSource)
{
    public async Task<IEnumerable<SchoolClass>> GetAllAsync()
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QueryAsync<SchoolClass>("SELECT id, name, grade FROM class order by name"); //only a short test, will be improved in the future! - Christian
    }
}