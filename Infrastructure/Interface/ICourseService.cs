namespace Infrastructure.Interface;

using Domain.Entities;

public interface ICourseService
{
    int CreateCourse(Course course);
    List<Course> GetAllCourses();
    int UpdateCourse(Course course);
    int DeleteCourse(int id);
    Course? GetCourseById(int id);
    List<Course> GetStudentPerCourse();
    Course GetMostPopularCourse();
    List<Course> GetLeastPopularCourses();
    List<Course> GetTopThreeCourses();
}
