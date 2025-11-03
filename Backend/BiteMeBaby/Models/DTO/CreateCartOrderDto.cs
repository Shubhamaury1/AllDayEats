namespace BiteMeBaby.Models.DTO
{
    //public class CreateCartOrderDto
    //{
    //    public int UId { get; set; }
    //    public int PId { get; set; }
    //}

    public class CreateCartOrderDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int ProductQuantity { get; set; }
        public int Quantity { get; set; }
    }

}
