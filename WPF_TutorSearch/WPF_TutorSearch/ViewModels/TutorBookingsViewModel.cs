using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class TutorBookingsViewModel
{
    private readonly IUnitOfWork _uow = new UnitOfWork();
    private readonly int _tutorId;

    public TutorBookingsViewModel(int tutorId)
    {
        _tutorId = tutorId;
    }

    public List<object> LoadBookings()
    {
        return _uow.Bookings.GetByTutorId(_tutorId)
            .Select(b =>
            {
                var slot = _uow.Schedule.GetById(b.SlotId);
                return (object)new
                {
                    b.ClientName,
                    b.ClientEmail,
                    SlotTime = slot?.StartTime.ToString("dd.MM.yyyy HH:mm") ?? "-"
                };
            })
            .ToList();
    }
}
