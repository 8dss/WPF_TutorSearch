using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface IScheduleRepository : IRepository<ScheduleSlot>
{
    List<ScheduleSlot> GetByTutorId(int tutorId);

    List<ScheduleSlot> GetAvailableByTutorId(int tutorId);
}
