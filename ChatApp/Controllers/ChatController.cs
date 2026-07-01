using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentEmail = User.Identity?.Name;

            var currentUser = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return RedirectToPage("/Account/Login",
                    new { area = "Identity" });

            // Rooms of the current user
            var rooms = await _context.RoomUsers
                .Where(x => x.UserId == currentUser.Id)
                .Include(x => x.ChatRoom)
                .Select(x => x.ChatRoom)
                .OrderBy(x => x.Name)
                .ToListAsync();

            var roomNames = rooms
                .Select(x => x.Name)
                .ToList();

            // Logs visible to the current user
            var logs = await _context.ChatLogs
                .Where(log =>

                    (log.IsPrivate &&
                     (log.SenderEmail == currentEmail ||
                      log.ReceiverEmail == currentEmail))

                    ||

                    (!log.IsPrivate &&
                     log.RoomName != null &&
                     roomNames.Contains(log.RoomName))

                    ||

                    (!log.IsPrivate &&
                     log.RoomName == null)

                )
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();

            List<ApplicationUser> members = new();

            bool isOwner = false;

            if (rooms.Any())
            {
                var firstRoom = rooms.First();

                members = await _context.RoomUsers
                    .Where(x => x.ChatRoomId == firstRoom.Id)
                    .Include(x => x.User)
                    .Select(x => x.User)
                    .OrderBy(x => x.Email)
                    .ToListAsync();

                isOwner = await _context.RoomUsers
                    .AnyAsync(x =>
                        x.ChatRoomId == firstRoom.Id &&
                        x.UserId == currentUser.Id &&
                        x.IsOwner);
            }

            var vm = new ChatViewModel
            {
                Users = await _userManager.Users
                    .OrderBy(x => x.Email)
                    .ToListAsync(),

                Rooms = rooms,

                Logs = logs,

                RoomMembers = members,

                IsOwner = isOwner
            };

            return View(vm);
        }
    }
}