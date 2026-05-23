namespace WPF_TutorSearch.Models;

public class Favorite
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public int TutorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Client? Client { get; set; }
    public Tutor? Tutor { get; set; }
}

