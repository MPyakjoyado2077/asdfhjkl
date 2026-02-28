using Infrastructure.Datacontext;
using Infrastructure.Interface;
using Dapper;
using Npgsql;
using System.Reflection.Metadata.Ecma335;
namespace Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{    private readonly DataContext connection = new();

    public double GetCompletionRate()
    {
        using var con=connection.GetConnection();
        var cmd =
        double result=
     
    }

}
