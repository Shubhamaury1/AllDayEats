namespace BiteMeBaby.Models.DTO
{
    public class VerifyRazorpayPaymentDto
    {
        public string RazorpayOrderId { get; set; }
        public string RazorpayPaymentId { get; set; }
        public string RazorpaySignature { get; set; }
    }
}
