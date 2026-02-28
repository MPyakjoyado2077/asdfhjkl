using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext connection = new();

    public int CreateStudent(Student student)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"insert into students (fullname,email,phone,enrolmentdate) Values(@fullname,@email,@phone,@enrolmentdate)";
        int result = con.Execute(cmd, new Student());
        return result;
    }

    public int DeleteStudent(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"delete from students Where id=@id";
        int result = con.Execute(cmd, new { id });
        return result;
    }

    public List<Student> GetAllStudents()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from students";
        var results = con.Query<Student>(cmd).ToList();
        return results;
    }

    public List<Student> GetDroppedOutStudent()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select s.fullname from students s
join studentgroups st on s.id=st.studentid
Where status='Отчислен'";
        var results = con.Query<Student>(cmd).ToList();
        return results;
    }

    public List<Student> GetGraduatedStudent()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select s.fullname from students s
join studentgroups st on s.id=st.studentid
Where status='Завершил'";
        var results = con.Query<Student>(cmd).ToList();
        return results;
    }

    public Student? GetStudentById(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from students Where id =@id";
        var result = con.QuerySingleOrDefault<Student>(cmd);
        return result;
    }

    public List<Student> GetStudentWithGroups()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select s.fullname, g.groupname from students s
join studentgroups st on s.id=st.studentid
join groups g on st.groupid=g.id";
        var results = con.Query<Student>(cmd).ToList();
        return results;
    }

    public List<Student> GetStudentWithoutGroups()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select * from students s
Where not exists 
 (select studentid from studentgroups sg
 Where sg.studentid=s.id)";
        var results = con.Query<Student>(cmd).ToList();
        return results;
    }

    public int UpdateStudent(Student student)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"update students
             Set fullname=@fullname,email=@email,
             phone=@phone,enrolmentdate=@enrolmentdate
              Where id=@id ";
        var result = con.Execute(cmd, student);
        return result;
    }
}
