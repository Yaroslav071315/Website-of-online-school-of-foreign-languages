using System.ComponentModel.DataAnnotations;
using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.ViewModels
{
    public class ConversationViewModel
    {
        public ApplicationUser OtherUser { get; set; }
        public List<ChatMessage> Messages { get; set; }
        public string NewMessage { get; set; }
    }

    public class ChatListViewModel
    {
        public List<ConversationSummary> Conversations { get; set; }
    }

    public class ConversationSummary
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }
}