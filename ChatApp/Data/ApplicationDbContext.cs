using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Data
{
    public class ApplicationDbContext
       : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ChatRoom> ChatRooms { get; set; }

        public DbSet<RoomUser> RoomUsers { get; set; }

        public DbSet<ChatLog> ChatLogs { get; set; }

        protected override void OnModelCreating(
            ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<RoomUser>()
                .HasKey(x => new
                {
                    x.ChatRoomId,
                    x.UserId
                });
        }
    }
}
