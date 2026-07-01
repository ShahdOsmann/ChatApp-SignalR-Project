using ChatApp.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        private static readonly Dictionary<string, string> ConnectedUsers = new();

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public override async Task OnConnectedAsync()
        {
            var email = Context.User?.Identity?.Name;

            if (!string.IsNullOrEmpty(email))
            {
                ConnectedUsers[email] = Context.ConnectionId;

                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Email == email);

                if (user != null)
                {
                    var rooms = await _context.RoomUsers
                        .Where(x => x.UserId == user.Id)
                        .Include(x => x.ChatRoom)
                        .Select(x => x.ChatRoom.Name)
                        .ToListAsync();

                    foreach (var room in rooms)
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, room);
                    }
                }
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var email = Context.User?.Identity?.Name;

            if (!string.IsNullOrEmpty(email))
            {
                ConnectedUsers.Remove(email);
            }

            await base.OnDisconnectedAsync(exception);
        }

        private async Task SavePublicLog(string message, string? roomName = null)
        {
            _context.ChatLogs.Add(new ChatLog
            {
                Message = message,
                CreatedAt = DateTime.Now,
                IsPrivate = false,
                RoomName = roomName
            });

            await _context.SaveChangesAsync();
        }

        private async Task SavePrivateLog(string sender, string receiver, string message)
        {
            _context.ChatLogs.Add(new ChatLog
            {
                Message = message,
                CreatedAt = DateTime.Now,
                IsPrivate = true,
                SenderEmail = sender,
                ReceiverEmail = receiver
            });

            await _context.SaveChangesAsync();
        }

        public async Task CreateRoom(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName))
                return;

            roomName = roomName.Trim();

            if (await _context.ChatRooms.AnyAsync(r => r.Name == roomName))
                return;

            var room = new ChatRoom
            {
                Name = roomName
            };

            _context.ChatRooms.Add(room);
            await _context.SaveChangesAsync();

            var currentEmail = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentEmail))
                return;

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return;

            _context.RoomUsers.Add(new RoomUser
            {
                ChatRoomId = room.Id,
                UserId = currentUser.Id,
                IsOwner = true
            });

            await _context.SaveChangesAsync();

            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

            await SavePublicLog($"Room created: {roomName}", roomName);

            await Clients.Caller.SendAsync("RoomCreated", roomName);

            await Clients.Group(roomName)
                .SendAsync("ReceiveLog", $"Room created: {roomName}");
        }
        public async Task DeleteRoom(string roomName)
        {
            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == roomName);

            if (room == null)
                return;

            var currentEmail = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentEmail))
                return;

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return;

            // Only the room owner can delete the room
            bool isOwner = await _context.RoomUsers.AnyAsync(x =>
                x.ChatRoomId == room.Id &&
                x.UserId == currentUser.Id &&
                x.IsOwner);

            if (!isOwner)
            {
                await Clients.Caller.SendAsync(
                    "ReceiveLog",
                    "Only the room owner can delete this room.");

                return;
            }

            // Get all room members before deleting anything
            var memberEmails = await _context.RoomUsers
                .Where(x => x.ChatRoomId == room.Id)
                .Include(x => x.User)
                .Select(x => x.User.Email)
                .ToListAsync();

            // Remove online users from the SignalR group
            foreach (var email in memberEmails)
            {
                if (ConnectedUsers.TryGetValue(email, out var connectionId))
                {
                    await Groups.RemoveFromGroupAsync(
                        connectionId,
                        roomName);
                }
            }

            // Delete room members
            _context.RoomUsers.RemoveRange(
                _context.RoomUsers.Where(x => x.ChatRoomId == room.Id));

            // Delete room
            _context.ChatRooms.Remove(room);

            await _context.SaveChangesAsync();

            // Save log
            await SavePublicLog(
                $"Room deleted: {roomName}",
                roomName);

            // Notify only the room members
            foreach (var email in memberEmails)
            {
                if (ConnectedUsers.TryGetValue(email, out var connectionId))
                {
                    await Clients.Client(connectionId)
                        .SendAsync("RoomDeleted", roomName);

                    await Clients.Client(connectionId)
                        .SendAsync(
                            "ReceiveLog",
                            $"Room '{roomName}' has been deleted.");
                }
            }
        }
        public async Task AddUserToRoom(string roomName, string userEmail)
        {
            var currentEmail = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentEmail))
                return;

            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == roomName);

            if (room == null)
                return;

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return;

            bool isOwner = await _context.RoomUsers.AnyAsync(x =>
            x.ChatRoomId == room.Id &&
            x.UserId == currentUser.Id &&
            x.IsOwner);

            if (!isOwner)
            {
                await Clients.Caller.SendAsync(
                    "ReceiveLog",
                    "Only the room owner can add users.");

                return;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == userEmail);

            if (user == null)
                return;

            bool exists = await _context.RoomUsers.AnyAsync(x =>
                x.ChatRoomId == room.Id &&
                x.UserId == user.Id);

            if (exists)
                return;

            _context.RoomUsers.Add(new RoomUser
            {
                ChatRoomId = room.Id,
                UserId = user.Id,
                IsOwner = false
            });

            await _context.SaveChangesAsync();

            await SavePublicLog($"{userEmail} joined room '{roomName}'", roomName);

            if (ConnectedUsers.TryGetValue(userEmail, out var connectionId))
            {
                await Groups.AddToGroupAsync(connectionId, roomName);

                await Clients.Client(connectionId)
                    .SendAsync("RoomCreated", roomName);

                await Clients.Client(connectionId)
                    .SendAsync(
                        "ReceiveLog",
                        $"You were added to room '{roomName}'");
            }

            await Clients.Group(roomName)
                .SendAsync(
                    "ReceiveLog",
                    $"{userEmail} joined room '{roomName}'");
        }

        public async Task SendRoomMessage(string roomName, string message)
        {
            var sender = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(sender))
                return;

            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == roomName);

            if (room == null)
                return;

            var senderUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == sender);

            if (senderUser == null)
                return;

            bool isMember = await _context.RoomUsers.AnyAsync(x =>
                x.ChatRoomId == room.Id &&
                x.UserId == senderUser.Id);

            if (!isMember)
            {
                await Clients.Caller.SendAsync(
                    "ReceiveLog",
                    "You are not a member of this room.");

                return;
            }

            await SavePublicLog($"{sender}: {message}", roomName);

            await Clients.Group(roomName)
                .SendAsync(
                    "ReceiveLog",
                    $"{sender}: {message}");
        }

        public async Task SendPrivateMessage(string userEmail, string message)
        {
            var sender = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(sender))
                return;

            await SavePrivateLog(sender, userEmail, message);

            if (ConnectedUsers.TryGetValue(userEmail, out var receiverConnection))
            {
                await Clients.Client(receiverConnection)
                    .SendAsync(
                        "ReceiveLog",
                        $"Private message from {sender}: {message}");
            }

            await Clients.Caller
                .SendAsync(
                    "ReceiveLog",
                    $"Private message to {userEmail}: {message}");
        }
        public async Task GetRoomMembers(string roomName)
        {
            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == roomName);

            if (room == null)
                return;

            var members = await _context.RoomUsers
                .Where(x => x.ChatRoomId == room.Id)
                .Include(x => x.User)
                .Select(x => x.User.Email)
                .OrderBy(x => x)
                .ToListAsync();

            await Clients.Caller.SendAsync(
                "ReceiveRoomMembers",
                members);
        }
        public async Task GetRoomOwnerStatus(string roomName)
        {
            var currentEmail = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentEmail))
                return;

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return;

            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(x => x.Name == roomName);

            if (room == null)
                return;

            bool isOwner = await _context.RoomUsers.AnyAsync(x =>
                x.ChatRoomId == room.Id &&
                x.UserId == currentUser.Id &&
                x.IsOwner);

            await Clients.Caller.SendAsync(
                "ReceiveOwnerStatus",
                isOwner);
        }
        public async Task RemoveUserFromRoom(string roomName, string userEmail)
        {
            var currentEmail = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentEmail))
                return;

            var room = await _context.ChatRooms
                .FirstOrDefaultAsync(r => r.Name == roomName);

            if (room == null)
                return;

            var currentUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == currentEmail);

            if (currentUser == null)
                return;

            // Only room members can remove users
            bool isOwner = await _context.RoomUsers.AnyAsync(x =>
            x.ChatRoomId == room.Id &&
            x.UserId == currentUser.Id &&
            x.IsOwner);

            if (!isOwner)
            {
                await Clients.Caller.SendAsync(
                    "ReceiveLog",
                    "Only the room owner can remove users.");

                return;
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == userEmail);

            if (user == null)
                return;

            var roomUser = await _context.RoomUsers
                .FirstOrDefaultAsync(x =>
                    x.ChatRoomId == room.Id &&
                    x.UserId == user.Id);

            if (roomUser == null)
                return;

            _context.RoomUsers.Remove(roomUser);

            await _context.SaveChangesAsync();

            await SavePublicLog(
                $"{userEmail} was removed from room '{roomName}'",
                roomName);

            // If the removed user is online
            if (ConnectedUsers.TryGetValue(userEmail, out var connectionId))
            {
                await Groups.RemoveFromGroupAsync(
                    connectionId,
                    roomName);

                // Remove the room from their dropdown
                await Clients.Client(connectionId)
                    .SendAsync("RoomDeleted", roomName);

                await Clients.Client(connectionId)
                    .SendAsync(
                        "ReceiveLog",
                        $"You were removed from room '{roomName}'");
            }

            // Refresh member list for everyone still in the room
            var members = await _context.RoomUsers
                .Where(x => x.ChatRoomId == room.Id)
                .Include(x => x.User)
                .Select(x => x.User.Email)
                .OrderBy(x => x)
                .ToListAsync();

            await Clients.Group(roomName)
                .SendAsync("ReceiveRoomMembers", members);

            await Clients.Group(roomName)
                .SendAsync(
                    "ReceiveLog",
                    $"{userEmail} was removed from room '{roomName}'");
        }
        public async Task GetUserRooms()
        {
            var email = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(email))
                return;

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
                return;

            var rooms = await _context.RoomUsers
                .Where(x => x.UserId == user.Id)
                .Include(x => x.ChatRoom)
                .Select(x => x.ChatRoom.Name)
                .ToListAsync();

            await Clients.Caller.SendAsync("ReceiveUserRooms", rooms);
        }
        public async Task GetRoomMessages(string roomName)
        {
            var messages = await _context.ChatLogs
                .Where(x => !x.IsPrivate && x.RoomName == roomName)
                .OrderBy(x => x.CreatedAt)
                .Select(x => x.Message)
                .ToListAsync();

            await Clients.Caller.SendAsync(
                "ReceiveRoomMessages",
                messages);
        }
        public async Task GetUsers()
        {
            var users = await _context.Users
                .Select(x => x.Email)
                .OrderBy(x => x)
                .ToListAsync();

            await Clients.Caller.SendAsync("ReceiveUsers", users);
        }
        public async Task GetPrivateMessages(string otherUser)
        {
            var currentUser = Context.User?.Identity?.Name;

            if (string.IsNullOrEmpty(currentUser))
                return;

            var messages = await _context.ChatLogs
                .Where(x =>
                    x.IsPrivate &&
                    (
                        (x.SenderEmail == currentUser &&
                         x.ReceiverEmail == otherUser)

                        ||

                        (x.SenderEmail == otherUser &&
                         x.ReceiverEmail == currentUser)
                    ))
                .OrderBy(x => x.CreatedAt)
                .Select(x =>
                    $"{x.SenderEmail}: {x.Message}")
                .ToListAsync();

            await Clients.Caller.SendAsync(
                "ReceivePrivateMessages",
                messages);
        }
    }
}