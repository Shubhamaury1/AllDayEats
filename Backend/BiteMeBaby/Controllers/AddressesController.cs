using BiteMeBaby.Data;
using BiteMeBaby.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {
        private readonly UserDbContext _context;

        public AddressesController(UserDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Address>>> GetAddresses()
        {
            //return  _context.Addresses.ToList();
            return Ok(await _context.Addresses.ToListAsync());

        }
        [Authorize(Roles = "Admin,User")]
        [HttpGet("{userid}")]
        public async Task<ActionResult<IEnumerable<Address>>> GetAddressByUserID(int userid)
        {
            var addresses = await _context.Addresses.Where(a => a.UID == userid).ToListAsync();
            if (addresses == null) return NotFound("No addresses found for the given user.");
           
            return Ok(addresses);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        public async Task<ActionResult<Address>> Post(Address address)
        {
            if (address == null )
            {
                return BadRequest("Bad Request");
            }

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            return Ok(address);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPut("{userid}")]
        public async Task<IActionResult> Put(int userid, Address address)
        {
            // Ensure the address belongs to the user using userUID
            var existingAddress = await _context.Addresses
                .Where(a => a.UID == userid && a.Id == address.Id)  // Ensure address belongs to the user
                .FirstOrDefaultAsync();

            if (existingAddress == null)
            {
                return NotFound("Address not found or does not belong to the current user.");
            }

            // Update the address fields
            existingAddress.AddressType = address.AddressType;
            existingAddress.UserName = address.UserName;
            existingAddress.HouseNumber = address.HouseNumber;
            existingAddress.Locality = address.Locality;
            existingAddress.City = address.City;
            existingAddress.PinCode = address.PinCode;
            existingAddress.LandMark = address.LandMark;
            existingAddress.Country = address.Country;
            existingAddress.Phone = address.Phone;  // Assuming phone should also be updated

            await _context.SaveChangesAsync();
            return Ok("Successfully updated.");
        }

        // Delete address for a given user (only the address belonging to the user can be deleted)
        [Authorize(Roles = "Admin,User")]
        [HttpDelete("{userid}")]
        public async Task<ActionResult> Delete(int userid)
        {
            var address = await _context.Addresses
                .Where(a => a.UID == userid)  
                .FirstOrDefaultAsync();

            if (address == null)
            {
                return NotFound("Address not found or does not belong to the current user.");
            }

            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();

            return Ok("Deleted Successfully");
        }
    }
}
