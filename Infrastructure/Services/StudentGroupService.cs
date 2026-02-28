using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class StudentGroupGroupService : IStudentGroupService
{
    private readonly DataContext connection = new();

    public int CreateStudentGroup(StudentGroup studentGroup)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"insert into studentgroups (studentid,courseid,status) Values(@studentid,@courseid,@status)";
        int result = con.Execute(cmd, new StudentGroup());
        return result;
    }

    public int DeleteStudentGroup(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"delete from studentgroups Where id=@id";
        int result = con.Execute(cmd, new { id });
        return result;
    }

    public List<StudentGroup> GetAllStudentGroups()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from studentgroups";
        var results = con.Query<StudentGroup>(cmd).ToList();
        return results;
    }

    public StudentGroup? GetStudentGroupById(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from studentgroups Where id =@id";
        var result = con.QuerySingleOrDefault<StudentGroup>(cmd);
        return result;
    }


    public int UpdateStudentGroup(StudentGroup studentGroup)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"update studentGroups
             Set studentid=@studentid,courseid=@courseid,status=@status
              Where id=@id ";
        var result = con.Execute(cmd, studentGroup);
        return result;
    }
}
