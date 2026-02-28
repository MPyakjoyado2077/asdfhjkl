using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStudentGroupService
{
int CreateStudentGroup(StudentGroup studentGroup);
    List<StudentGroup> GetAllStudentGroups();
    int UpdateStudentGroup(StudentGroup studentGroup);
    int DeleteStudentGroup(int id);
    StudentGroup? GetStudentGroupById(int id);
}
