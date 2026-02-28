using System.Data;
using Dapper;
using Npgsql;

namespace Infrastructure.Datacontext;

public class DataContext
{
    private readonly string con =
        @$"Host=localhost;
        Port=5432;
        Username=postgres;
        Database=adonethome5;
        Password=12345";

    public IDbConnection GetConnection()
    {
        var connection = new NpgsqlConnection(con);
        connection.Open();
        return connection;
    }
}
