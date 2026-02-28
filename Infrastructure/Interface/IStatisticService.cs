using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStatisticService
{
    int GetTotalStudentsCount();
    int GetTotalGroupsCount();
    int GetTotalCoursesCount();
    int GetTotalMentorsCount();
    List<Group> GetAllStartDates();
}
