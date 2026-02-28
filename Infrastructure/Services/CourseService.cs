namespace Infrastructure.Services;

using System.Collections.Generic;
using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;
using Npgsql;

public class CourseService : ICourseService
{
    private readonly DataContext connection = new();

    public int CreateCourse(Course Course)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"insert into courses (title,description,durationweeks) Values(@title,@description,@durationweeks)";
        int result = con.Execute(cmd, new Course());
        return result;
    }

    public int DeleteCourse(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"delete from courses Where id=@id";
        int result = con.Execute(cmd, new { id });
        return result;
    }

    public List<Course> GetAllCourses()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from courses";
        var results = con.Query<Course>(cmd).ToList();
        return results;
    }

    public Course? GetCourseById(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from courses Where id =@id";
        var result = con.QuerySingleOrDefault<Course>(cmd);
        return result;
    }

    public int UpdateCourse(Course course)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"update courses Set title=@title,
            description=@description,
            durationweeks=@durationweeks
             Where id=@id";
        var result = con.Execute(cmd, course);
        return result;
    }

    public List<Course> GetLeastPopularCourses()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"
        select c.title, count(sg.studentid) as stcount
        from Courses c
        join groups g on c.id = g.courseid
        join studentgroups sg on g.id = sg.groupid
        group by c.title
        order by stcount asc
        limit 3
";
        var results = con.Query<Course>(cmd).ToList();
        return results;
    }

    public Course GetMostPopularCourse()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select c.title, count(sg.studentid) as stcount
        FROM courses c
        join groups g on c.id = g.courseid
        join studentgroups sg on g.id = sg.groupid
        group by c.title
        order by stcount desc
		limit 1";
        var results = con.QueryFirstOrDefault<Course>(cmd);
        return results;
    }

    public List<Course> GetStudentPerCourse()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"
        select c.title, count(sg.studentid) as stcount
        FROM courses c
        join groups g on c.id = g.courseid
        join studentgroups sg on g.id = sg.groupid
        group by c.title
        order by stcount desc";
        var results = con.Query<Course>(cmd).ToList();
        return results;
    }

    public List<Course> GetTopThreeCourses()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"
        select c.title, count(sg.studentid) as stcount
        from Courses c
        join groups g on c.id = g.courseid
        join studentgroups sg on g.id = sg.groupid
        group by c.title
        order by stcount desc
        limit 3";
        var results = con.Query<Course>(cmd).ToList();
        return results;
    }
}
