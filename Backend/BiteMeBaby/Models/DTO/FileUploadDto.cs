using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace BiteMeBaby.Models.DTO
{
    public class FileUploadDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public int Price { get; set; }

        public string Description { get; set; }

        [Required]
        public string Category { get; set; }

        public float Rating { get; set; }
        public int TotalProductQuantity { get; set; } = 1;

        [Required]
        public IFormFile File { get; set; }
        public bool Isactive { get; set; } = false;  
    }
}
