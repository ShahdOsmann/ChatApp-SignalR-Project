namespace ChatApp.Data
{
    public class RoomUser
    {
        public int ChatRoomId { get; set; }

        public string UserId { get; set; } = string.Empty;

        // NEW
        public bool IsOwner { get; set; }

        public ChatRoom ChatRoom { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;
    }
}