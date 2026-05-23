using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories
{
    public interface IChatRepository
    {
        List<ChatMessage> GetConversation(string studentEmail, string tutorEmail);
        List<ChatMessage> GetConversation(int clientId, int tutorId);
        void Add(ChatMessage message);
    }
}
