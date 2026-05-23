namespace WPF_TutorSearch.Models;

public class ScheduleSlot
{
    public int Id { get; set; }
    public int TutorId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public bool IsBooked { get; set; }

    public Tutor? Tutor { get; set; }
}
