namespace ChatDesktop
{
    partial class ChatForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUser = new Label();
            label1 = new Label();
            lstRooms = new ListBox();
            label2 = new Label();
            lstMessages = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            btnCreateRoom = new Button();
            btnAddUser = new Button();
            btnDeleteRoom = new Button();
            btnPrivateMessage = new Button();
            txtRoomName = new TextBox();
            label3 = new Label();
            lstUsers = new ListBox();
            txtPrivateMessage = new TextBox();
            lstPrivateMessages = new ListBox();
            label4 = new Label();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(77, 61);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(105, 20);
            lblUser.TabIndex = 0;
            lblUser.Text = "Logged in as:  ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 106);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 1;
            label1.Text = "Rooms";
            // 
            // lstRooms
            // 
            lstRooms.FormattingEnabled = true;
            lstRooms.Location = new Point(77, 141);
            lstRooms.Name = "lstRooms";
            lstRooms.Size = new Size(200, 164);
            lstRooms.TabIndex = 2;
            lstRooms.SelectedIndexChanged += lstRooms_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(357, 106);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 3;
            label2.Text = "Messages";
            // 
            // lstMessages
            // 
            lstMessages.FormattingEnabled = true;
            lstMessages.Location = new Point(343, 141);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(362, 164);
            lstMessages.TabIndex = 4;
            lstMessages.SelectedIndexChanged += lstMessages_SelectedIndexChanged;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(77, 334);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(595, 27);
            txtMessage.TabIndex = 5;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(679, 332);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 6;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click_1;
            // 
            // btnCreateRoom
            // 
            btnCreateRoom.Location = new Point(77, 391);
            btnCreateRoom.Name = "btnCreateRoom";
            btnCreateRoom.Size = new Size(274, 29);
            btnCreateRoom.TabIndex = 7;
            btnCreateRoom.Text = "Create Room";
            btnCreateRoom.UseVisualStyleBackColor = true;
            btnCreateRoom.Click += btnCreateRoom_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(77, 470);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(274, 29);
            btnAddUser.TabIndex = 8;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnDeleteRoom
            // 
            btnDeleteRoom.Location = new Point(77, 426);
            btnDeleteRoom.Name = "btnDeleteRoom";
            btnDeleteRoom.Size = new Size(274, 29);
            btnDeleteRoom.TabIndex = 9;
            btnDeleteRoom.Text = "Delete Room";
            btnDeleteRoom.UseVisualStyleBackColor = true;
            btnDeleteRoom.Click += btnDeleteRoom_Click;
            // 
            // btnPrivateMessage
            // 
            btnPrivateMessage.Location = new Point(77, 517);
            btnPrivateMessage.Name = "btnPrivateMessage";
            btnPrivateMessage.Size = new Size(274, 29);
            btnPrivateMessage.TabIndex = 10;
            btnPrivateMessage.Text = "Private Message";
            btnPrivateMessage.UseVisualStyleBackColor = true;
            btnPrivateMessage.Click += btnPrivateMessage_Click;
            // 
            // txtRoomName
            // 
            txtRoomName.Location = new Point(382, 393);
            txtRoomName.Name = "txtRoomName";
            txtRoomName.Size = new Size(290, 27);
            txtRoomName.TabIndex = 11;
            txtRoomName.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(758, 106);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 12;
            label3.Text = "Users";
            label3.Click += label3_Click;
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.Location = new Point(749, 141);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(157, 164);
            lstUsers.TabIndex = 13;
            lstUsers.SelectedIndexChanged += lstUsers_SelectedIndexChanged;
            // 
            // txtPrivateMessage
            // 
            txtPrivateMessage.Location = new Point(382, 517);
            txtPrivateMessage.Name = "txtPrivateMessage";
            txtPrivateMessage.Size = new Size(290, 27);
            txtPrivateMessage.TabIndex = 14;
            // 
            // lstPrivateMessages
            // 
            lstPrivateMessages.FormattingEnabled = true;
            lstPrivateMessages.Location = new Point(678, 391);
            lstPrivateMessages.Name = "lstPrivateMessages";
            lstPrivateMessages.Size = new Size(297, 144);
            lstPrivateMessages.TabIndex = 15;
            lstPrivateMessages.SelectedIndexChanged += lstPrivateMessages_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(679, 368);
            label4.Name = "label4";
            label4.Size = new Size(123, 20);
            label4.TabIndex = 16;
            label4.Text = "private messages";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(826, 41);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 17;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(987, 578);
            Controls.Add(btnLogout);
            Controls.Add(label4);
            Controls.Add(lstPrivateMessages);
            Controls.Add(txtPrivateMessage);
            Controls.Add(lstUsers);
            Controls.Add(label3);
            Controls.Add(txtRoomName);
            Controls.Add(btnPrivateMessage);
            Controls.Add(btnDeleteRoom);
            Controls.Add(btnAddUser);
            Controls.Add(btnCreateRoom);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lstMessages);
            Controls.Add(label2);
            Controls.Add(lstRooms);
            Controls.Add(label1);
            Controls.Add(lblUser);
            Name = "ChatForm";
            Text = "ChatForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label lblUser;
        private Label label1;
        private ListBox lstRooms;
        private Label label2;
        private ListBox lstMessages;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnCreateRoom;
        private Button btnAddUser;
        private Button btnDeleteRoom;
        private Button btnPrivateMessage;
        private TextBox txtRoomName;
        private Label label3;
        private ListBox lstUsers;
        private TextBox txtPrivateMessage;
        private ListBox lstPrivateMessages;
        private Label label4;
        private Button btnLogout;
    }
}