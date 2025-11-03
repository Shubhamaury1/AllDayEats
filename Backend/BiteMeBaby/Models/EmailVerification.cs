using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteMeBaby.Models
{
    public class EmailVerification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string OtpHash { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public bool Used { get; set; } = false;

        public int Attempts { get; set; } = 0;

        public DateTime Date_Time { get; set; } = DateTime.UtcNow;
    }
}
