namespace WPF_TutorSearch.Models;

public class ChatMessage
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public int TutorId { get; set; }

    public string SenderEmail { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; }

    public Client Client { get; set; } = null!;
    public Tutor Tutor { get; set; } = null!;
}
