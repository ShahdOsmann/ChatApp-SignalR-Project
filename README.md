# ChatApp 

A real-time chat application built with **ASP.NET Core MVC (.NET 9)** and **SignalR**. The project provides secure authentication, room-based communication, private messaging, real-time updates, and SQL Server persistence.

In addition to the web application, the solution also includes a lightweight Windows Forms desktop client that connects to the same SignalR backend, demonstrating support for multiple client applications.

---

# Features

## Authentication
- User Registration
- User Login
- ASP.NET Core Identity
- Secure authentication and authorization

## Chat Rooms
- Create chat rooms
- Delete chat rooms
- Automatic room ownership
- Join rooms automatically after creation
- View only rooms the logged-in user belongs to

## Room Management
- Add users to rooms
- Remove users from rooms
- View room members
- Owner-based permissions:
  - Only the room owner can add users
  - Only the room owner can remove users
  - Only the room owner can delete the room

## Messaging
- Real-time room messaging
- Private messaging between users
- Room-specific chat history
- Persistent message storage
- Private messages visible only to sender and receiver

## Real-Time Communication
- SignalR-based communication
- Live room creation and deletion
- Live member updates
- Instant room messages
- Instant private messages
- Automatic synchronization for connected users

## Desktop Client
The solution also contains a Windows Forms desktop client that connects to the same SignalR Hub and shares the same authentication and chat backend.

The desktop application supports:

- User login
- Room creation
- Room deletion
- Sending room messages
- Sending private messages
- Viewing room history
- Viewing available rooms
- Viewing users
- Automatic reconnection

---

# Technologies

### Backend
- ASP.NET Core MVC (.NET 9)
- ASP.NET Core Identity
- SignalR
- Entity Framework Core
- SQL Server

### Frontend
- Razor Views
- Bootstrap 5
- JavaScript
- HTML5
- CSS3

### Desktop
- Windows Forms (.NET)
- SignalR Client

---

# Architecture

```
                SQL Server
                     │
                     │
        Entity Framework Core
                     │
                     │
             ASP.NET Core MVC
                     │
             SignalR Chat Hub
            /                 \
           /                   \
      Web MVC Client      Desktop Client
```

---

# Installation

## Clone the repository

```bash
git clone https://github.com/YourUsername/ChatApp.git
```

Navigate to the project

```bash
cd ChatApp
```

---

## Restore packages

```bash
dotnet restore
```

---

## Configure SQL Server

Update the connection string inside:

```
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ChatAppDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## Apply migrations

```bash
dotnet ef database update
```

---

## Run

```bash
dotnet run
```

---

# Usage

1. Register multiple users.
2. Login using different accounts.
3. Create a room.
4. Add users to the room.
5. Send room messages.
6. Send private messages.
7. Remove users (room owner only).
8. Delete rooms (room owner only).

Open multiple browser windows or use the desktop application simultaneously to observe real-time communication.

---

# Security

- ASP.NET Core Identity authentication
- Authorization required for all chat operations
- Owner-based room management
- Room membership validation
- Private message isolation

---

# Future Improvements

- Online/Offline user presence
- Typing indicator
- Message timestamps
- File and image sharing
- Emoji support
- Read receipts
- User profile pictures
- Search messages
- Message editing and deletion
- Responsive mobile interface
- Push notifications


---

# Author

**Shahd Osman**

Backend Developer
 
 
