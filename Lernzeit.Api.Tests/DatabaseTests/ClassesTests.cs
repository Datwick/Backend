using System.Net.Http.Json;
using Dapper;
using Lernzeit.Api.Models;
using Lernzeit.Api.Tests.Helpers;
using MySqlConnector;

namespace Lernzeit.Api.Tests.DatabaseTests;

[Collection(DatabaseCollection.Name)]
public class ClassesTests(DatabaseFixture database) : DatabaseTestBase(database)
{
    [Fact]
    public async Task GetAll_ReturnsClassesFromDatabase()
    {
        await using (var connection = new MySqlConnection(ConnectionString))
        {
            await connection.ExecuteAsync("INSERT INTO class(id, name, grade) VALUES (@id, @name, @grade)",
                new { id = "c1", name = "1aAPC", grade = 1 });
        }

        var client = Factory.CreateClientWithToken(TestTokens.Create("Anna.Huber@students.bs-linz2.ac.at"));
        var classes = await client.GetFromJsonAsync<List<SchoolClass>>("api/classes");
        
        var schoolClass = Assert.Single(classes!);
        Assert.Equal("c1", schoolClass.Id);
        Assert.Equal("1aAPC", schoolClass.Name);
        Assert.Equal(1, schoolClass.Grade);
        
    }
}