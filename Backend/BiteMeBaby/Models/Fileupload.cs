using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteMeBaby.Models
{
    public class Fileupload
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }
        [Required]
        [MaxLength(4)]
        public int Price{ get; set; }

        public  string Description { get; set; }
        [Required]
        [MaxLength(50)]
        public string Category { get; set; }
        public float Rating { get; set; }
        public string ImageUrl { get; set; }
        public int TotalProductQuantity { get; set; } = 1;
        public bool Isactive { get; set; } = false;

    }
}
