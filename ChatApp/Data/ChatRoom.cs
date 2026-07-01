namespace ChatApp.Data
{
    public class ChatRoom
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public ICollection<RoomUser> RoomUsers { get; set; }
            = new List<RoomUser>();
    }
}