using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStudentService
{
    int CreateStudent(Student student);
    List<Student> GetAllStudents();
    int UpdateStudent(Student student);
    int DeleteStudent(int id);
    Student? GetStudentById(int id);
    List<Student>GetStudentWithGroups();
    List<Student>GetStudentWithoutGroups();
    List<Student>GetDroppedOutStudent();
    List<Student>GetGraduatedStudent();
}
