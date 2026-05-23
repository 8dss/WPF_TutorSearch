using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class TutorScheduleViewModel
{
    private readonly int _tutorId;
    private readonly IUnitOfWork _uow = new UnitOfWork();

    public TutorScheduleViewModel(int tutorId)
    {
        _tutorId = tutorId;
    }

    public List<ScheduleSlot> LoadSlots()
    {
        return _uow.Schedule.GetByTutorId(_tutorId)
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public bool TryAddSlot(DateTime? selectedDate, string hourText,
        string minuteText, out string error)
    {
        error = string.Empty;

        if (selectedDate == null ||
            !int.TryParse(hourText,   out int hour)   ||
            !int.TryParse(minuteText, out int minute)  ||
            hour < 0 || hour > 23 || minute < 0 || minute > 59)
        {
            error = "Введите корректные дату и время.";
            return false;
        }

        DateTime start = selectedDate.Value.Date.AddHours(hour).AddMinutes(minute);
        if (start <= DateTime.Now)
        {
            error = "Нельзя добавить слот в прошлом. Выберите будущее время.";
            return false;
        }

        _uow.Schedule.Add(new ScheduleSlot
        {
            TutorId         = _tutorId,
            StartTime       = start,
            DurationMinutes = 60,
            IsBooked        = false
        });
        _uow.Commit();

        return true;
    }

    public bool TryDeleteSlot(ScheduleSlot? slot, out string error)
    {
        error = string.Empty;

        if (slot == null)
            return false;

        if (slot.IsBooked)
        {
            error = "Нельзя удалить уже забронированный слот.";
            return false;
        }

        _uow.Schedule.Delete(slot.Id);
        _uow.Commit();
        return true;
    }
}
