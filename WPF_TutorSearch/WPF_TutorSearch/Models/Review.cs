using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WPF_TutorSearch.Models;

public class Review : INotifyPropertyChanged
{
    public int Id { get; set; }
    public int TutorId { get; set; }
    public int ClientId { get; set; }
    public string AuthorName { get; set; } = "Клиент";
    public string AuthorEmail { get; set; } = "";
    public string Comment { get; set; } = "";
    public int Rating { get; set; } 

    private int _likes;
    public int Likes
    {
        get => _likes;
        set { _likes = value; OnPropertyChanged(); }
    }

    private int _dislikes;
    public int Dislikes
    {
        get => _dislikes;
        set { _dislikes = value; OnPropertyChanged(); }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public Tutor? Tutor { get; set; }
    public Client? Client { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}