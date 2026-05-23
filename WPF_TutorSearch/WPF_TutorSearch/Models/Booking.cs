namespace WPF_TutorSearch.Models;

public class Booking
{
    public int Id { get; set; }
    public int TutorId { get; set; }
    public int SlotId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public string ClientEmail { get; set; } = "";
    public DateTime BookedAt { get; set; } = DateTime.Now;

    public Tutor? Tutor { get; set; }
    public ScheduleSlot? Slot { get; set; }
    public Client? Client { get; set; }
}
