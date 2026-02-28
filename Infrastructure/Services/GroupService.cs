using Dapper;
using Domain.Entities;
using Infrastructure.Datacontext;
using Infrastructure.Interface;

namespace Infrastructure.Services;

public class GroupService : IGroupService
{
    private readonly DataContext connection = new();

    public int CreateGroup(Group group)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"insert into groups (groupname,courseid,
        mentorid,startdate,
        enddate) values(@groupname,@courseid,
        @mentorid,@startdate,@enddate)";
        int result = con.Execute(cmd, new Group());
        return result;
    }

    public int DeleteGroup(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"delete from groups Where id=@id";
        int result = con.Execute(cmd, new { id });
        return result;
    }

    public List<Group> GetAllGroups()
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from groups";
        var results = con.Query<Group>(cmd).ToList();
        return results;
    }

    public Group? GetGroupById(int id)
    {
        using var con = connection.GetConnection();
        var cmd = @$"select * from groups Where id =@id";
        var result = con.QuerySingleOrDefault<Group>(cmd);
        return result;
    }

    public int UpdateGroup(Group group)
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"update groups Set groupname=@groupname,
        courseid=@courseid,
        mentorid=@mentorid,startdate=@startdate,
        enddate=@enddate where id =@id";
        var result = con.Execute(cmd, group);
        return result;
    }

    public List<Group> GetStudentPerGroup()
    {
        using var con = connection.GetConnection();
        var cmd =
            @$"select g.groupname,Count(st.studentid)
from studentgroups st
join groups g on g.id=st.groupid
group by g.groupname";
        var results = con.Query<Group>(cmd).ToList();
        return results;
    }

    public List<Group> GetEmptyGroups()
    {
         using var con = connection.GetConnection();
        var cmd =
            @$"select g.* from groups g
join studentgroups sg on sg.groupid=g.id
Where sg.studentid is null";
        var results = con.Query<Group>(cmd).ToList();
        return results;
        
    }
}
