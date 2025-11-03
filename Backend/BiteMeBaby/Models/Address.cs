
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteMeBaby.Models
{
    
    public class Address
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
        public int Id { get; set; }
        public int UID { get; set; }

        [MaxLength(100)]
        public string AddressType { get; set; }

        [MaxLength(50)]
        public String UserName { get; set; }

        [MaxLength(50)]
        public string HouseNumber { get; set; }

        [MaxLength(100)]
        public string Locality { get; set; }

        [MaxLength(50)]
        public string City { get; set; }

        [MaxLength(50)]
        public string Region { get; set; }

        [MaxLength(6)]
        public string PinCode { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }


        [Phone]
        [MaxLength(15)]
        public string Phone { get; set; }
        public string LandMark { get; set; }

    }
}
