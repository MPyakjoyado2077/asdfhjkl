using Domain.Entities;

namespace Infrastructure.Interface;

public interface IMentorService
{
    int CreateMentor(Mentor mentor);
    List<Mentor> GetAllMentors();
    int UpdateMentor(Mentor mentor);
    int DeleteMentor(int id);
    Mentor? GetMentorById(int id);
    Mentor GetMentorWithMostStudents();
    List<Mentor> GetMentorWithMultipleCourses(); 
}
