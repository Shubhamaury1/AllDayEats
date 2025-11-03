using System;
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
    public class OrdersControllers(UserDbContext context) : ControllerBase
    {
        private readonly UserDbContext _context = context;

        // GET all orders
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _context.Orders
                //.Include(o => o.Address)
                .Include(o => o.Trackers)
                .ToListAsync();

            return Ok(orders.Select(order => new
            {
                order.Id,
                order.ProductName,
                order.ProductPrice,
                order.OrderQuantity,
                order.TotalPrice,
                order.ImageUrl,
                OrderDate = order.OrderDate.ToString("dd-MM-yyyy"),
                Trackers = order.Trackers.Any()
        ? order.Trackers.Select(t => new { t.Status, TrackerDate = t.ChangedAt.ToString("dd-MM-yyyy") })
        : new[] { new { Status = "Confirmed", TrackerDate = DateTime.Now.ToString("dd-MM-yyyy") } }
            }));
        }

        // GET order by Id
        [HttpGet("order/{id}")]
        public async Task<ActionResult> Get(int id)
        {
            var order = await _context.Orders
                //.Include(o => o.Address)
                .Include(o => o.Trackers)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return Ok("Order not found");

            return Ok(new
            {
                order.Id,
                order.UId,
                order.ProductName,
                order.ProductPrice,
                order.OrderQuantity,
                order.TotalPrice,
                order.PaymentMethod,
                order.ImageUrl,
                OrderDate = order.OrderDate.ToString("dd-MM-yyyy"),
                Address = $"Name: {order.UserName}, Phone: {order.Phone}, Type: {order.AddressType}, " +
              $"House No: {order.HouseNumber}, Locality: {order.Locality}, City: {order.City}, " +
              $"PinCode: {order.PinCode}, Region: {order.Region}, Landmark: {order.LandMark}, Country: {order.Country}",
                Trackers = order.Trackers.Any()
        ? order.Trackers.Select(t => new { t.Status, TrackerDate = t.ChangedAt.ToString("dd-MM-yyyy") })
        : new[] { new { Status = "Confirmed", TrackerDate = DateTime.Now.ToString("dd-MM-yyyy") } }
            });
        }

        // GET order by userId
        
        [HttpGet("{userId}")]
        public async Task<ActionResult> GetOrderById(int userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UId == userId)
                .OrderByDescending(o => o.OrderDate)  // sort according to OrderDate
                .Include(o => o.Trackers)
                .ToListAsync();
            if (orders.Count==0) return NotFound("Order not found");
            //return Ok(orders);
            return Ok(orders.Select(order => new
            {
                order.Id,
                order.ProductName,
                order.ProductPrice,
                order.OrderQuantity,
                order.ImageUrl,
                OrderDate = order.OrderDate.ToString("dd-MM-yyyy"),
                Trackers = order.Trackers.Any()
            ? order.Trackers.Select(t => new { t.Status, TrackerDate = t.ChangedAt.ToString("dd-MM-yyyy") })
            : new[] { new { Status = "Confirmed", TrackerDate = DateTime.Now.ToString("dd-MM-yyyy") } }

            }));
        }
        
        [HttpGet("bestseller")]
        public async Task<ActionResult> GetBestSellers()
        {
            var bestSellers = await (from order in _context.Orders
                                     join product in _context.FileUploads
                                     on order.PId equals product.Id
                                     //where product.TotalProductQuantity > 0  // use to check only available products
                                     group new { order, product } by new
                                     {
                                         product.Id,
                                         product.Name,
                                         product.ImageUrl,
                                         product.Price,
                                         product.TotalProductQuantity,
                                         product.Rating,
                                         product.Description
                                     } into g
                                     where g.Key.TotalProductQuantity > 0 // ✅ Only include if stock > 0
                                     select new
                                     {
                                         PId = g.Key.Id,
                                         ProductName = g.Key.Name,
                                         ImageUrl = g.Key.ImageUrl,
                                         ProductPrice = g.Key.Price,
                                         TotalQuantitySold = g.Sum(x => x.order.OrderQuantity),
                                         TotalProductQuantity = g.Key.TotalProductQuantity,
                                         Rating = g.Key.Rating,
                                         Description = g.Key.Description
                                     })
                                    .OrderByDescending(g => g.TotalQuantitySold)
                                    .Take(6)
                                    .ToListAsync();

            return Ok(bestSellers);
        }


        // Create a new order from cart items
        [HttpPost]
        public async Task<ActionResult> Post(CreateOrderDto orderRequest)
        {
           //Console.WriteLine(orderRequest.UId);
            // Retrieve all itemt from the user in the cart
            var cartItem = await (from c in _context.Carts
                                  join f in _context.FileUploads on c.PId equals f.Id
                                  where c.UId == orderRequest.UId
                                  select new
                                  {
                                      c.PId,
                                      c.PQunatity,
                                      f.Name,
                                      f.Price,
                                      f.ImageUrl
                                  }).ToListAsync();
            //Console.WriteLine("CART COUNT"+cartItem.Count());
            if (cartItem == null) return BadRequest("Cart is empty.");

            var address = await _context.Addresses.FindAsync(orderRequest.AddressId);
            //Console.WriteLine(address);
            if (address == null) return BadRequest("Address not found.");

            var totalPrice = cartItem.Sum(item => item.Price * item.PQunatity);
            foreach (var item in cartItem)
            {
               //Console.WriteLine("ITEM"+item);
                var order = new Order
                {
                    UId = orderRequest.UId,
                    PId = item.PId,
                    ProductName = item.Name,
                    ProductPrice = item.Price,
                    OrderQuantity = item.PQunatity,
                    TotalPrice = item.Price * item.PQunatity,
                   // AddressId = orderRequest.AddressId,
                    ImageUrl = item.ImageUrl,
                    Status = "Confirmed",
                    OrderDate = DateOnly.FromDateTime(DateTime.Now),
                    PaymentMethod = orderRequest.PaymentMethod,


                    // Copy address fields
                    UserName = address.UserName,
                    Phone = address.Phone,
                    HouseNumber = address.HouseNumber,
                    LandMark = address.LandMark,
                    AddressType = address.AddressType,
                    PinCode = address.PinCode,
                    City = address.City,
                    Region = address.Region,

                    Locality = address.Locality,
                    Country = address.Country,
                   
                   
                };
                // Add each order to the Orders table
               // Console.WriteLine("ORDER"+order);
                _context.Orders.Add(order);

                // now, update the total product quantity in the FileUploads table
                var totalProductQuantity = await _context.FileUploads.FirstOrDefaultAsync(f => f.Id == item.PId);
                if (totalProductQuantity != null)
                {
                    // Check if enough stock is available
                    if (totalProductQuantity.TotalProductQuantity < item.PQunatity)
                        return BadRequest($"Not enough stock for {totalProductQuantity.Name}. Available quantity: {totalProductQuantity.TotalProductQuantity}");

                    // Deduct the ordered quantity from the total product quantity
                    totalProductQuantity.TotalProductQuantity -= item.PQunatity;

                    // Update the product in the database
                    _context.FileUploads.Update(totalProductQuantity);
                }
                else
                {
                    return BadRequest($"Product not found with ID {item.PId}");
                }
            }
            // Save changes to the Orders table
            await _context.SaveChangesAsync();

            // Remove from cart
            var cartToRemove = _context.Carts.Where(c => c.UId == orderRequest.UId).ToList();
            if (cartToRemove.Any())
            {
                _context.Carts.RemoveRange(cartToRemove);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                Message = "Order Successful",
                OrderCount = cartItem.Count,
                TotalAmount = totalPrice,
       
            });
        }
    }
}




