namespace WPF_TutorSearch.Models;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string PhotoPath { get; set; } = "";
    public bool IsBlocked { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public List<int> FavoriteTutorIds { get; set; } = [];
    public decimal Balance { get; set; }

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}