using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class StatisticService : IStatisticService
{
    private readonly DataContext connection = new();

    public List<Group> GetAllStartDates()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select Distinct(startdate) from groups";
        var results = con.Query<Group>(cmd).ToList();
        return results;
    }

    public int GetTotalCoursesCount()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select Count(*) from courses";
        var result = con.ExecuteScalar<int>(cmd);
        return result;
    }

    public int GetTotalGroupsCount()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select Count(*) from groups";
        var result = con.ExecuteScalar<int>(cmd);
        return result;
    }

    public int GetTotalMentorsCount()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select Count(*) from mentors";
        var result = con.ExecuteScalar<int>(cmd);
        return result;
    }

    public int GetTotalStudentsCount()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select Count(*) from students";
        var result = con.ExecuteScalar<int>(cmd);
        return result;
    }
}
