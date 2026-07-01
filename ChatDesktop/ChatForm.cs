using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatDesktop
{
    public partial class ChatForm : Form
    {
        private readonly string _email;
        private readonly string _userId;
        private HubConnection _connection;
        private string? _currentRoom;

        public ChatForm(string email, string userId)
        {
            InitializeComponent();

            _email = email;
            _userId = userId;

            lblUser.Text = $"Logged in as: {_email}";

            InitializeSignalR();

            this.Load += ChatForm_Load;
        }

        private async void ChatForm_Load(object sender, EventArgs e)
        {
            await ConnectAsync();
        }

        // =========================
        // SIGNALR INIT
        // =========================
        private void InitializeSignalR()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7208/chatHub", options =>
                {
                    options.AccessTokenProvider = () =>
                        Task.FromResult(AppSession.Token);
                })
                .WithAutomaticReconnect()
                .Build();
            _connection.On<string>("RoomCreated", roomName =>
            {
                Invoke(new Action(() =>
                {
                    if (!lstRooms.Items.Contains(roomName))
                    {
                        lstRooms.Items.Add(roomName);
                    }

                    lstRooms.SelectedItem = roomName;

                    lstMessages.Items.Clear();
                    lstMessages.Items.Add($"Room '{roomName}' created.");

                    _currentRoom = roomName;
                }));
            });

            _connection.On<string>("RoomDeleted", roomName =>
            {
                Invoke(new Action(() =>
                {
                    lstRooms.Items.Remove(roomName);

                    if (_currentRoom == roomName)
                    {
                        _currentRoom = null;
                        lstMessages.Items.Clear();
                    }

                    lstMessages.Items.Add($"Room '{roomName}' was deleted.");
                }));
            });
            _connection.On<List<string>>("ReceiveUsers", users =>
            {
                Invoke(new Action(() =>
                {
                    MessageBox.Show($"Users received: {users.Count}");

                    lstUsers.Items.Clear();

                    foreach (var user in users)
                        lstUsers.Items.Add(user);
                }));
            });
            // =========================
            // Receive new messages
            // =========================
            _connection.On<string>("ReceiveLog", message =>
            {
                Invoke(new Action(() =>
                {
                    lstMessages.Items.Add(message);
                }));
            });
            _connection.On<string>("ReceiveLog", message =>
            {
                Invoke(new Action(() =>
                {
                    if (message.StartsWith("Private"))
                        lstPrivateMessages.Items.Add(message);
                    else
                        lstMessages.Items.Add(message);
                }));
            });
            // =========================
            // Receive previous room messages
            // =========================
            _connection.On<List<string>>("ReceiveRoomMessages", messages =>
            {
                Invoke(new Action(() =>
                {
                    lstMessages.Items.Clear();

                    foreach (var message in messages)
                    {
                        lstMessages.Items.Add(message);
                    }
                }));
            });

            // =========================
            // Receive room members
            // =========================
            _connection.On<List<string>>("ReceiveRoomMembers", members =>
            {
                Invoke(new Action(() =>
                {
                    lstMessages.Items.Add("----- Room Members -----");

                    foreach (var m in members)
                        lstMessages.Items.Add(m);
                }));
            });

            // =========================
            // Receive rooms
            // =========================
            _connection.On<List<string>>("ReceiveUserRooms", rooms =>
            {
                Invoke(new Action(() =>
                {
                    lstRooms.Items.Clear();

                    if (rooms == null || rooms.Count == 0)
                    {
                        lstMessages.Items.Add("No rooms found.");
                        return;
                    }

                    foreach (var room in rooms)
                        lstRooms.Items.Add(room);

                    lstMessages.Items.Add($"Loaded {rooms.Count} rooms ✔");
                }));
            });
            _connection.On<List<string>>("ReceivePrivateMessages", messages =>
            {
                Invoke(new Action(() =>
                {
                    lstPrivateMessages.Items.Clear();

                    foreach (var message in messages)
                        lstPrivateMessages.Items.Add(message);
                }));
            });
            // =========================
            // Reconnect
            // =========================
            _connection.Reconnected += async _ =>
            {
                await _connection.InvokeAsync("GetUserRooms");
                await _connection.InvokeAsync("GetUsers");
            };
        }

        // =========================
        // CONNECT
        // =========================
        private async Task ConnectAsync()
        {
            try
            {
                await _connection.StartAsync();

                lstMessages.Items.Add("Connected ✔");

                await _connection.InvokeAsync("GetUserRooms");

                await _connection.InvokeAsync("GetUsers");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

        // =========================
        // ROOM SELECT
        // =========================
        private async void lstRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Room selected");
            if (lstRooms.SelectedItem == null)
                return;

            _currentRoom = lstRooms.SelectedItem.ToString();

            try
            {
                await _connection.InvokeAsync(
                    "GetRoomMessages",
                    _currentRoom);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // SEND MESSAGE
        // =========================
        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentRoom))
            {
                MessageBox.Show("Select a room first");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            try
            {
                await _connection.InvokeAsync(
                    "SendRoomMessage",
                    _currentRoom,
                    txtMessage.Text);

                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private async void btnCreateRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomName.Text))
            {
                MessageBox.Show("Enter a room name");
                return;
            }
            try
            {
                await _connection.InvokeAsync(
                    "CreateRoom",
                    txtRoomName.Text);
                txtRoomName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentRoom))
            {
                MessageBox.Show("Select a room first.");
                return;
            }

            var result = MessageBox.Show(
                $"Delete '{_currentRoom}' ?",
                "Delete Room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                await _connection.InvokeAsync(
                    "DeleteRoom",
                    _currentRoom);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (_currentRoom == null)
            {
                MessageBox.Show("Select a room first.");
                return;
            }

            if (lstUsers.SelectedItem == null)
            {
                MessageBox.Show("Select a user.");
                return;
            }

            string email = lstUsers.SelectedItem.ToString();

            try
            {
                await _connection.InvokeAsync(
                    "AddUserToRoom",
                    _currentRoom,
                    email);
                await _connection.InvokeAsync("GetUsers");

                MessageBox.Show($"{email} added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {

        }

        private async void btnPrivateMessage_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem == null)
            {
                MessageBox.Show("Select a user first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrivateMessage.Text))
            {
                MessageBox.Show("Enter a message.");
                return;
            }

            string receiver = lstUsers.SelectedItem.ToString();

            if (receiver == _email)
            {
                MessageBox.Show("You cannot send a message to yourself.");
                return;
            }

            try
            {
                await _connection.InvokeAsync(
     "SendPrivateMessage",
     receiver,
     txtPrivateMessage.Text);

                txtPrivateMessage.Clear();

                // Reload the conversation
                await _connection.InvokeAsync(
                    "GetPrivateMessages",
                    receiver);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lstPrivateMessages_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem == null)
                return;

            string otherUser = lstUsers.SelectedItem.ToString();

            if (otherUser == _email)
                return;

            try
            {
                await _connection.InvokeAsync(
                    "GetPrivateMessages",
                    otherUser);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        private async void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                if (_connection != null)
                {
                    await _connection.StopAsync();
                    await _connection.DisposeAsync();
                }
            }
            catch
            {
                // Ignore disconnect errors
            }

            Form1 login = new Form1();

            login.Show();

            this.Hide();
        }
    }
}