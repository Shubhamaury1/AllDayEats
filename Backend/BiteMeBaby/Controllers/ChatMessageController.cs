using Microsoft.AspNetCore.Mvc;
using BiteMeBaby.Data;
using Microsoft.EntityFrameworkCore;
using BiteMeBaby.Models;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly UserDbContext _context;
        public ChatController(UserDbContext context)
        {
            _context = context;
        }

        [HttpGet("history/{userA}/{userB}")]
        public async Task<IActionResult> GetHistory(string userA, string userB)
        {
            var history = await _context.ChatMessages
                .Where(m => (m.SenderId == userA && m.ReceiverId == userB)
                         || (m.SenderId == userB && m.ReceiverId == userA))
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            return Ok(history);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.Name, u.IsAdmin })
                .ToListAsync();
            return Ok(users);
        }

        // Read or unread messages from userB to userA
        [HttpPost("markread/{userA}/{userB}")]
        public async Task<IActionResult> MarkAsRead(string userA, string userB)
        {
            var unread = await _context.ChatMessages
                .Where(m => m.SenderId == userB && m.ReceiverId == userA && !m.IsRead)
                .ToListAsync();

            if (unread.Any())
            {
                unread.ForEach(m => m.IsRead = true);
                await _context.SaveChangesAsync();
            }

            return Ok(new { updated = unread.Count });
        }

        [HttpGet("unreadcount/{adminId}")]
        public async Task<IActionResult> GetUnreadCounts(string adminId)
        {
            var unreadCounts = await _context.ChatMessages
                .Where(m => m.ReceiverId == adminId && !m.IsRead)
                .GroupBy(m => m.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            return Ok(unreadCounts);
        }
        // end of Read or unread messages from userB to userA
    }
}
