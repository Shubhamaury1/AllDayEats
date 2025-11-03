using BiteMeBaby.Data;
using BiteMeBaby.Models;
using BiteMeBaby.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Web.Helpers;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController(UserDbContext context) : ControllerBase
    {
        private readonly UserDbContext _context = context;

        //GET api/<CartsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cart>>> GetCarts()
        {
            return Ok(await _context.Carts.ToListAsync());
        }
        //GET api/<CartsController>/6
        [HttpGet("{id}")]
        public async Task<ActionResult<Cart>> GetCartbyID(int id)
        {
            var cart = await (from c in _context.Carts
                              where c.UId == id
                              join p in _context.Products on c.PId equals p.Id
                              select new { p.Id, p.Name, p.Price, p.ProductQuantity, Quantity = c.PQunatity, }).ToListAsync();

            if (cart == null || cart.Count == 0)
             {
               return NotFound(new { Message = "Cart is empty" });
             }

                return Ok(cart);
        }

       

        [HttpPost]
        public async Task<ActionResult> Post(Cart cart)
        {
            if (cart == null)
            {
                return BadRequest();
            }

            var product = await _context.FileUploads.FindAsync(cart.PId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // Check if the requested quantity is available in stock
            if (product.TotalProductQuantity < cart.PQunatity)
            {
                return BadRequest($"Not enough stock for {product.Name}. Available quantity: {product.TotalProductQuantity}");
            }

            var existingCart = await _context.Carts
                .FirstOrDefaultAsync(t => t.UId == cart.UId && t.PId == cart.PId);

            if (existingCart != null)
            {
                // Check if we are trying to add more than stock
                if (existingCart.PQunatity + cart.PQunatity > product.TotalProductQuantity)
                {
                    return BadRequest("Cannot add more than available stock.");
                }

                existingCart.PQunatity += cart.PQunatity;
                await _context.SaveChangesAsync();
                return Ok(existingCart);
            }
            else
            {
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
                return Ok(cart);
            }
        }


        [HttpPut("{id},{CQuantity}")]
        public async Task<IActionResult> Put(int id, int CQuantity)
        {
            var existingCart = await _context.Carts.FindAsync(id);
            if (existingCart == null)
            {
                return NotFound();
            }

            var product = await _context.FileUploads.FindAsync(existingCart.PId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            // Check if the requested quantity is available in stock
            if (product.TotalProductQuantity < CQuantity)
            {
                return BadRequest($"Not enough stock for {product.Name}. Available quantity: {product.TotalProductQuantity}");
            }

            existingCart.PQunatity = CQuantity;
            await _context.SaveChangesAsync();
            return Ok("Product Quantity Updated Successfully");
        }


        // DELETE api/<CartsController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Deleted Successful" });
        }

    }
}
