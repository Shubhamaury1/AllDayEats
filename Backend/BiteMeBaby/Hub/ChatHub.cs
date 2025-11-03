//using BiteMeBaby.Data;
//using BiteMeBaby.Models;
//using Microsoft.AspNetCore.SignalR;
//using System.Collections.Concurrent;

//namespace BiteMeBaby.Hubs
//{
//    public class ChatHub : Hub
//    {
//        private readonly UserDbContext _dbContext;
//        private static readonly ConcurrentDictionary<string, string> _connections = new();

//        public ChatHub(UserDbContext dbContext)
//        {
//            _dbContext = dbContext;
//        }

//        public override async Task OnConnectedAsync()
//        {
//            var http = Context.GetHttpContext();
//            var userId = http.Request.Query["userId"].ToString();

//            if (!string.IsNullOrEmpty(userId))
//            {
//                _connections[userId] = Context.ConnectionId;
//                Console.WriteLine($"User connected: {userId} (ConnId: {Context.ConnectionId})");
//            }

//            await base.OnConnectedAsync();
//        }

//        public override async Task OnDisconnectedAsync(Exception exception)
//        {
//            var kv = _connections.FirstOrDefault(x => x.Value == Context.ConnectionId);
//            if (!string.IsNullOrEmpty(kv.Key))
//            {
//                _connections.TryRemove(kv.Key, out _);
//                Console.WriteLine($"User disconnected: {kv.Key}");
//            }

//            await base.OnDisconnectedAsync(exception);
//        }

//        public async Task SendMessage(string senderId, string receiverId, string message)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(message))
//                    throw new Exception("Message cannot be empty");

//                if (!int.TryParse(senderId, out int sid) || !int.TryParse(receiverId, out int rid))
//                    throw new Exception("Invalid sender/receiver IDs");

//                var sender = await _dbContext.Users.FindAsync(sid);
//                var receiver = await _dbContext.Users.FindAsync(rid);

//                if (sender == null || receiver == null)
//                    throw new Exception($"Sender ({senderId}) or Receiver ({receiverId}) not found");

//                if (!sender.IsAdmin && !receiver.IsAdmin)
//                    throw new Exception("Only admin <-> user chat allowed");

//                var chat = new ChatMessage
//                {
//                    SenderId = senderId,
//                    ReceiverId = receiverId,
//                    Message = message,
//                    Timestamp = DateTime.UtcNow
//                };

//                _dbContext.ChatMessages.Add(chat);
//                await _dbContext.SaveChangesAsync();

//                if (_connections.TryGetValue(receiverId, out var recvConn))
//                    await Clients.Client(recvConn).SendAsync("ReceiveMessage", chat);

//                if (_connections.TryGetValue(senderId, out var sendConn))
//                    await Clients.Client(sendConn).SendAsync("ReceiveMessage", chat);
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"SendMessage ERROR: {ex.Message}");
//                throw new HubException(ex.Message);
//            }
//        }
//    }
//}



using BiteMeBaby.Data;
using BiteMeBaby.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;

namespace BiteMeBaby.Hubs
{
    public class ChatHub : Hub
    {
        private readonly UserDbContext _dbContext;
        private static readonly ConcurrentDictionary<string, string> _connections = new();

        public ChatHub(UserDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var userId = http.Request.Query["userId"].ToString();

            if (!string.IsNullOrEmpty(userId))
            {
                _connections[userId] = Context.ConnectionId;
                Console.WriteLine($"User connected: {userId}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var kv = _connections.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!string.IsNullOrEmpty(kv.Key))
            {
                _connections.TryRemove(kv.Key, out _);
                Console.WriteLine($"User disconnected: {kv.Key}");
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new Exception("Message cannot be empty");


                // Get the current admin dynamically
                var currentAdmin = await _dbContext.Users
                    .Where(u => u.IsAdmin)
                    .FirstOrDefaultAsync();

                if (currentAdmin == null)
                    throw new Exception("No admin found in database!");

                string actualReceiverId = senderId == currentAdmin.Id.ToString()
                    ? receiverId
                    : currentAdmin.Id.ToString();


                var chat = new ChatMessage
                {
                    SenderId = senderId,
                    ReceiverId = actualReceiverId,
                    Message = message,
                    Timestamp = DateTime.UtcNow,
                    IsRead = false // unread for receiver
                };

                _dbContext.ChatMessages.Add(chat);
                await _dbContext.SaveChangesAsync();

                // Send message to receiver if connected
                if (_connections.TryGetValue(receiverId, out var recvConn))
                {
                    await Clients.Client(recvConn).SendAsync("ReceiveMessage", chat);
                }

                // Send back to sender too
                if (_connections.TryGetValue(senderId, out var sendConn))
                {
                    await Clients.Client(sendConn).SendAsync("ReceiveMessage", chat);
                }

                // If receiver is admin, send updated unread count
                var receiver = await _dbContext.Users.FindAsync(int.Parse(receiverId));
                if (receiver != null && receiver.IsAdmin)
                {
                    var unreadCount = _dbContext.ChatMessages
                        .Where(m => m.ReceiverId == receiverId && !m.IsRead)
                        .GroupBy(m => m.SenderId)
                        .Select(g => new { UserId = g.Key, Count = g.Count() })
                        .ToList();

                    await Clients.Client(recvConn)
                        .SendAsync("UnreadCountsUpdated", unreadCount);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SendMessage ERROR: {ex.Message}");
                throw new HubException(ex.Message);
            }
        }
    }
}


