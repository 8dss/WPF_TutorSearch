using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Models;

public class ScheduleRepository : IScheduleRepository
{
    private readonly TutorSearchDbContext _db;

    public ScheduleRepository(TutorSearchDbContext db)
    {
        _db = db;
    }


    public List<ScheduleSlot> GetAll()
        => _db.ScheduleSlots.AsNoTracking().ToList();

    public ScheduleSlot? GetById(int id)
        => _db.ScheduleSlots.AsNoTracking().FirstOrDefault(s => s.Id == id);

    public void Add(ScheduleSlot slot)
        => _db.ScheduleSlots.Add(slot);

    public void Update(ScheduleSlot slot)
        => _db.ScheduleSlots.Update(slot);

    public void Delete(int id)
    {
        var slot = _db.ScheduleSlots.FirstOrDefault(s => s.Id == id);
        if (slot != null)
            _db.ScheduleSlots.Remove(slot);
    }


    public List<ScheduleSlot> GetByTutorId(int tutorId)
        => _db.ScheduleSlots.AsNoTracking().Where(s => s.TutorId == tutorId).ToList();

    public List<ScheduleSlot> GetAvailableByTutorId(int tutorId)
        => _db.ScheduleSlots.AsNoTracking()
            .Where(s => s.TutorId == tutorId && !s.IsBooked)
            .OrderBy(s => s.StartTime)
            .ToList();
}
