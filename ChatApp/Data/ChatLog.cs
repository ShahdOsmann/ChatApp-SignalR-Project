namespace ChatApp.Data
{
    public class ChatLog
    {
        public int Id { get; set; }

        public string Message { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public bool IsPrivate { get; set; }

        // For private messages
        public string? SenderEmail { get; set; }

        public string? ReceiverEmail { get; set; }

        // NEW: for room messages/logs
        public string? RoomName { get; set; }
    }
}