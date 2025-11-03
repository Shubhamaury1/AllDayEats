using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteMeBaby.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; } = "";

        [Required]
        public required string Email { get; set; } = "";

        [Required]
        public required string Password { get; set; } = "";

        public bool IsAdmin { get; set; } = false;

    }
}
