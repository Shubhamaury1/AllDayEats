using BiteMeBaby.Data;
using BiteMeBaby.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserDbContext context) : ControllerBase
    {
        private readonly UserDbContext _context = context;


        // GET: api/<UsersController>
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return Ok(await _context.Users.ToListAsync());
        }

        // GET api/<UsersController>/5
        [Authorize(Roles = "Admin,User")]
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserbyID(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        // POST api/<UsersController>
        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<ActionResult> Post(User user)
        {
            if (user == null)
            {
                return BadRequest();
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUserbyID", new { id = user.Id }, user);

        }

        // PUT api/<UsersController>/5
        [Authorize(Roles = "Admin,User")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest("User ID mismatch");
            }
            var exuser = await _context.Users.FindAsync(id);
            if (exuser == null)
            {
                return NotFound();
            }

            exuser.Id = id;
            exuser.IsAdmin = user.IsAdmin;
            exuser.Name = user.Name;
            exuser.Email = user.Email;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/<UsersController>/5
        [Authorize(Roles = "User")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
