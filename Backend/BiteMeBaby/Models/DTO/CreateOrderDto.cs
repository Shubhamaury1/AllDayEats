namespace BiteMeBaby.Models.DTO
{
    public class CreateOrderDto
    {
        public int Id { get; set; }
        public int UId { get; set; }
        public int AddressId { get; set; }
        public string PaymentMethod { get; set; }
    }
}
