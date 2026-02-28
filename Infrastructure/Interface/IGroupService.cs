
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IGroupService
{
    
    int CreateGroup(Group group);
    List<Group> GetAllGroups();
    int UpdateGroup(Group group);
    int DeleteGroup(int id);
    Group? GetGroupById(int id);
    List<Group> GetStudentPerGroup();
    List<Group> GetEmptyGroups(); 
}
