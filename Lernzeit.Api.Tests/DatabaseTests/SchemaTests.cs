using Dapper;
using MySqlConnector;

namespace Lernzeit.Api.Tests.DatabaseTests;

[Collection(DatabaseCollection.Name)]
public class SchemaTests(DatabaseFixture database) : DatabaseTestBase(database)
{
    [Fact]
    public async Task User_WithoutClass_IsAllowed()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        
        var rows = await connection.ExecuteAsync(
            "INSERT INTO user (id, email, firstName, lastName) VALUES (@id, @email, @firstName, @lastName)", new
            {
                id = "u1", email = "teacher@bs-linz2.ac.at", firstName = "Max", lastName = "Lehrer"
            });
        
        Assert.Equal(1, rows);
    }

    [Fact]
    public async Task User_WithUnknownClass_IsRejected()
    {
        await using var connection = new MySqlConnection(ConnectionString);

        var exception = await Assert.ThrowsAsync<MySqlException>(() => connection.ExecuteAsync(
            "INSERT INTO user (id, email, firstName, lastName, classId) VALUES (@id, @email, @firstName, @lastName, @classId)",
            new
            {
                id = "u2", email = "student@students.bs-linz2.ac.at", firstName = "Anna", lastName = "Huber",
                classId = "missing"
            }
        ));

        Assert.Equal(MySqlErrorCode.NoReferencedRow2, exception.ErrorCode);
    }
}