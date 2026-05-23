namespace WPF_TutorSearch.Models;

public class Tutor
{
    public int Id { get; set; }

    public string AccountName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string DocumentPhotoPath { get; set; } = "";

    public string ShortName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Description { get; set; } = "";

    public string ImagePathsJson { get; set; } = "[]";
    public string SubjectsJson { get; set; } = "[]";

    public double Rating { get; set; }
    public decimal PricePerHour { get; set; }
    public bool CanTeachOnline { get; set; }
    public bool CanTeachOffline { get; set; }
    public string City { get; set; } = "";
    public int Experience { get; set; }

    public string ApprovalStatus { get; set; } = "Approved";

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<ScheduleSlot> ScheduleSlots { get; set; } = new List<ScheduleSlot>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<TutorWithdrawal> TutorWithdrawals { get; set; } = new List<TutorWithdrawal>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}
