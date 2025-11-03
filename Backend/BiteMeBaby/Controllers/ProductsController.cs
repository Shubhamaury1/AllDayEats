using BiteMeBaby.Data;
using BiteMeBaby.Migrations;
using BiteMeBaby.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(UserDbContext context) : ControllerBase
    {
        private readonly UserDbContext _context = context;

        //GET api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            //return _context.Products.ToList();
            return Ok(await _context.FileUploads.ToListAsync());
        }


        //GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductbyID(int id)
        {
            var product = await _context.FileUploads.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // POST api/<ProductsController>
        [HttpPost]
        public async Task<ActionResult> Post(Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);

        }

        // PUT api/<ProductssController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }
            var existingproduct = await _context.Products.FindAsync(id);
            if (existingproduct == null)
            {
                return NotFound();
            }

            existingproduct.Id = id;
            existingproduct.Name = product.Name;
            existingproduct.Price= product.Price;
            existingproduct.Description = product.Description;
        
           
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _context.FileUploads.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.FileUploads.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
