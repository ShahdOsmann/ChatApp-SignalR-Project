using ChatApp.Data;

namespace ChatApp.Models
{
    public class ChatViewModel
    {
        public List<ApplicationUser> Users { get; set; } = new();

        public List<ChatRoom> Rooms { get; set; } = new();

        public List<ChatLog> Logs { get; set; } = new();

        public List<ApplicationUser> RoomMembers { get; set; } = new();

        // NEW
        public bool IsOwner { get; set; }
    }
}