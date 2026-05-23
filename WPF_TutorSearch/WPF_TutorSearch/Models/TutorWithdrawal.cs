namespace WPF_TutorSearch.Models;

public class TutorWithdrawal
{
    public int Id { get; set; }
    public int TutorId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Tutor? Tutor { get; set; }
}

