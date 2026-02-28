using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class MentorService : IMentorService
{
    private readonly DataContext connection = new();

    public int CreateMentor(Mentor mentor)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"insert into mentors (fullname,email,phone,specialization) Values(@fullname,@email,@phone,@specialization)";
        int result = con.Execute(cmd, new Mentor());
        return result;
    }

    public int DeleteMentor(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"delete from mentors Where id=@id";
        int result = con.Execute(cmd, new { id });
        return result;
    }

    public List<Mentor> GetAllMentors()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from mentors";
        var results = con.Query<Mentor>(cmd).ToList();
        return results;
    }

    public Mentor? GetMentorById(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from mentors Where id =@id";
        var result = con.QuerySingleOrDefault<Mentor>(cmd);
        return result;
    }

    public int UpdateMentor(Mentor mentor)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"update Mentors Set fullname=@fullname,email=@email,phone=@phone,specialization=@specialization Where id=@id ";
        var result = con.Execute(cmd, mentor);
        return result;
    }

    public Mentor GetMentorWithMostStudents()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select m.fullname, count(sg.studentid) as stcount
        from mentors m
        join groups g on m.id = g.mentorid
        join studentgroups sg on g.id = sg.groupid
        group by m.fullname
        order by stcount desc
        limit 1";
        var result = con.QueryFirstOrDefault<Mentor>(cmd);
        return result;
    }

    public List<Mentor> GetMentorWithMultipleCourses()
    {
        using var con = connection.GetConnection();
        var cmd = @$" select m.fullname, count(distinct g.courseid)
        from mentors m
        join groups g on m.id = g.mentorid
        group by m.fullname
        having count(distinct g.CourseId) > 1";
        var results = con.Query<Mentor>(cmd).ToList();
        return results;
    }   
}
