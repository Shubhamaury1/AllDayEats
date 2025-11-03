namespace BiteMeBaby.Models.DTO
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public int UId { get; set; }
        public int PId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public int OrderQuantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Address { get; set; } = string.Empty;
    }
}
