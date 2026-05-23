using System.Windows;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class ChatWindow : Window
{
    private readonly IUnitOfWork _uow = new UnitOfWork();
    private readonly string _studentEmail;
    private readonly string _tutorEmail;
    private readonly string _currentUserEmail;
    private readonly int _clientId;
    private readonly int _tutorId;

    public ChatWindow(string studentEmail, string tutorEmail, string tutorDisplayName = "")
    {
        InitializeComponent();
        _studentEmail = studentEmail;
        _tutorEmail = tutorEmail;
        _currentUserEmail = studentEmail;
        _clientId = _uow.Clients.GetByEmail(studentEmail)?.Id ?? 0;
        _tutorId = _uow.Tutors.GetByEmail(tutorEmail)?.Id ?? 0;
        txtHeader.Text = string.IsNullOrWhiteSpace(tutorDisplayName)
            ? string.Format(Res("ChatWithTutorEmail"), _tutorEmail)
            : string.Format(Res("ChatWithTutor"), tutorDisplayName);
        RefreshMessages();
    }

    public ChatWindow(string tutorEmail, string studentEmail, bool isTutorView)
    {
        InitializeComponent();
        _tutorEmail = tutorEmail;
        _studentEmail = studentEmail;
        _currentUserEmail = tutorEmail;
        _clientId = _uow.Clients.GetByEmail(studentEmail)?.Id ?? 0;
        _tutorId = _uow.Tutors.GetByEmail(tutorEmail)?.Id ?? 0;
        txtHeader.Text = string.Format(Res("ChatWithStudent"), _studentEmail);
        RefreshMessages();
    }

    private void RefreshMessages()
    {
        var messages = _clientId > 0 && _tutorId > 0
            ? _uow.Chats.GetConversation(_clientId, _tutorId)
            : _uow.Chats.GetConversation(_studentEmail, _tutorEmail);

        var lines = BuildChatLines(messages, _currentUserEmail);

        lstMessages.ItemsSource = lines.Count == 0
            ? new[] { new { Text = Res("ChatNoMessages"), TimeText = "", IsMine = false } }
            : lines;

        if (lines.Count > 0)
            lstMessages.ScrollIntoView(lines[^1]);
    }

    private void Send_Click(object sender, RoutedEventArgs e)
    {
        var text = (txtMessage.Text ?? "").Trim();
        if (string.IsNullOrWhiteSpace(text))
            return;

        if (_clientId == 0 || _tutorId == 0)
            return;

        _uow.Chats.Add(new ChatMessage
        {
            ClientId = _clientId,
            TutorId = _tutorId,
            SenderEmail = _currentUserEmail,
            Text = text
        });

        txtMessage.Text = "";
        RefreshMessages();
    }

    private static string Res(string key)
        => Application.Current.Resources[key]?.ToString() ?? key;

    internal static List<object> BuildChatLines(IEnumerable<ChatMessage> messages, string currentUserEmail)
    {
        return messages
            .OrderBy(m => m.SentAt)
            .Select(m => (object)new
            {
                m.Text,
                TimeText = m.SentAt.ToString("dd.MM HH:mm"),
                IsMine = string.Equals(m.SenderEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();
    }
}
