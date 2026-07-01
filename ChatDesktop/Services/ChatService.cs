using Microsoft.AspNetCore.SignalR.Client;

namespace ChatAppDesktop.Services
{
    public class ChatService
    {
        private HubConnection? _connection;

        public event Action<string>? OnLogReceived;
        public event Action<string>? OnRoomCreated;
        public event Action<string>? OnRoomDeleted;
        public event Action<List<string>>? OnRoomMembersReceived;
        public event Action<bool>? OnOwnerStatusReceived;

        public async Task ConnectAsync()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7208/chatHub")
                .WithAutomaticReconnect()
                .Build();

            // Receive chat logs
            _connection.On<string>("ReceiveLog", (message) =>
            {
                OnLogReceived?.Invoke(message);
            });

            // Room created
            _connection.On<string>("RoomCreated", (roomName) =>
            {
                OnRoomCreated?.Invoke(roomName);
            });

            // Room deleted
            _connection.On<string>("RoomDeleted", (roomName) =>
            {
                OnRoomDeleted?.Invoke(roomName);
            });

            // Room members
            _connection.On<List<string>>("ReceiveRoomMembers", (members) =>
            {
                OnRoomMembersReceived?.Invoke(members);
            });

            // Owner status
            _connection.On<bool>("ReceiveOwnerStatus", (isOwner) =>
            {
                OnOwnerStatusReceived?.Invoke(isOwner);
            });

            await _connection.StartAsync();
        }

        public async Task CreateRoom(string roomName)
        {
            await _connection!.InvokeAsync("CreateRoom", roomName);
        }

        public async Task DeleteRoom(string roomName)
        {
            await _connection!.InvokeAsync("DeleteRoom", roomName);
        }

        public async Task SendRoomMessage(string roomName, string message)
        {
            await _connection!.InvokeAsync("SendRoomMessage", roomName, message);
        }

        public async Task SendPrivateMessage(string email, string message)
        {
            await _connection!.InvokeAsync("SendPrivateMessage", email, message);
        }

        public async Task AddUserToRoom(string roomName, string email)
        {
            await _connection!.InvokeAsync("AddUserToRoom", roomName, email);
        }

        public async Task RemoveUserFromRoom(string roomName, string email)
        {
            await _connection!.InvokeAsync("RemoveUserFromRoom", roomName, email);
        }

        public async Task GetRoomMembers(string roomName)
        {
            await _connection!.InvokeAsync("GetRoomMembers", roomName);
        }

        public async Task GetRoomOwnerStatus(string roomName)
        {
            await _connection!.InvokeAsync("GetRoomOwnerStatus", roomName);
        }
    }
}