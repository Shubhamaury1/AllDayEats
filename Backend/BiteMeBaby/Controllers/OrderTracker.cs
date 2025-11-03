using BiteMeBaby.Data;
using BiteMeBaby.Models;
using BiteMeBaby.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderTrackersController(UserDbContext context) : ControllerBase
    {
        private readonly UserDbContext _context = context;


        // PUT: Update order status
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<ActionResult> UpdateOrderStatus(int id, UpdateOrderStatusDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound("Order not found");

            // Prevent status changes that don't follow the sequence (from Dispatched to Delivered directly)
            if ( order.Status == "Confirmed" && dto.Status != "Dispatched" ||
                order.Status == "Dispatched" && dto.Status != "Shipped" ||
                order.Status == "Shipped" && dto.Status != "Out for Delivery" ||
                order.Status == "Out for Delivery" && dto.Status != "Delivered")
            {
                return BadRequest("Invalid status transition.");
            }

            // Update the order status
            order.Status = dto.Status;

            // Add tracker entry
            var tracker = new OrderTracker
            {
                OrderId = order.Id,
                Status = dto.Status,
            };
            _context.OrderTrackers.Add(tracker);

            // Save changes to the database
            await _context.SaveChangesAsync();

            return Ok(new
            {
                order.Id,
                order.Status,
                Message = "Order status updated successfully",
            });
        }


    }

}
