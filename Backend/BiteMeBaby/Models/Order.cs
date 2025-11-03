
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteMeBaby.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UId { get; set; }
        public int PId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ProductPrice { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public int OrderQuantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        public string PaymentMethod { get; set; }


        // These are the copied address fields:
        public string AddressType { get; set; }
        public string UserName { get; set; }
        public string HouseNumber { get; set; }
        public string Locality { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PinCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string LandMark { get; set; }

        public string Status { get; set; } = "Pending";

        public List<OrderTracker> Trackers { get; set; } = new();

        public string ImageUrl { get; set; } = string.Empty;
        public DateOnly OrderDate { get; set; }
    }
}

