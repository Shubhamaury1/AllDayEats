using System.ComponentModel.DataAnnotations;

namespace BiteMeBaby.Models.DTO
{
    public class LoginDto
    {
     
        public required string Email { get; set; }
       
        public required string Password { get; set; }
    }
}
