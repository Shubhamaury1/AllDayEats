//using Microsoft.AspNetCore.Mvc;
//using Razorpay.Api;
//using System.Security.Cryptography;
//using System.Text;
//using BiteMeBaby.Models.DTO;
//using BiteMeBaby.Data;
//using Microsoft.AspNetCore.Authorization;

//namespace BiteMeBaby.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class RazorpayController : ControllerBase
//    {
//        private readonly string _keyId;
//        private readonly string _keySecret;
//        private readonly UserDbContext _context;

//        public RazorpayController(IConfiguration config, UserDbContext context)
//        {
//            _keyId = config["Razorpay:KeyId"];
//            _keySecret = config["Razorpay:KeySecret"];
//            _context = context;
//        }

//        // Create Razorpay order (server side)
//        [HttpPost("create-order")]

//        public IActionResult CreateOrder([FromBody] CreateRazorpayOrderDto dto)
//        {
//            try
//            {

//                var amountInPaise = Convert.ToInt32(dto.Amount * 100m);

//                RazorpayClient client = new RazorpayClient(_keyId, _keySecret);

//                var options = new Dictionary<string, object>
//                {
//                    { "amount", amountInPaise },
//                    { "currency", dto.Currency ?? "INR" },
//                    { "payment_capture", 1 }
//                };

//                var order = client.Order.Create(options);

//                return Ok(new
//                {
//                    order_id = order["id"].ToString(),
//                    amount = order["amount"], 
//                    currency = order["currency"],
//                    key = _keyId,

//                });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { error = ex.Message });
//            }
//        }

//        // Verify signature returned by Razorpay Checkout
//        [HttpPost("verify-payment")]
//        [Authorize]
//        public async Task<IActionResult> VerifyPayment([FromBody] VerifyRazorpayPaymentDto dto)
//        {
//            try
//            {

//                var payload = dto.razorpay_order_id + "|" + dto.razorpay_payment_id;
//                var secretBytes = Encoding.UTF8.GetBytes(_keySecret);

//                using var hmac = new HMACSHA256(secretBytes);
//                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
//                var generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

//                if (generatedSignature != dto.razorpay_signature)
//                {
//                    return BadRequest(new { status = "invalid", message = "Signature mismatch" });
//                }

//                // Return success
//                return Ok(new { status = "success", message = "Payment verified" });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { error = ex.Message });
//            }
//        }
//    }
//}



//using Microsoft.AspNetCore.Mvc;
//using Razorpay.Api;
//using System.Security.Cryptography;
//using System.Text;
//using BiteMeBaby.Models.DTO;
//using BiteMeBaby.Data;
//using Microsoft.AspNetCore.Authorization;

//namespace BiteMeBaby.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class RazorpayController : ControllerBase
//    {
//        private readonly string _keyId;
//        private readonly string _keySecret;

//        public RazorpayController(IConfiguration config)
//        {
//            _keyId = config["RazorpaySettings:KeyId"];
//            _keySecret = config["RazorpaySettings:KeySecret"];
//        }

//        [HttpPost("create-order")]
//        [Authorize]
//        public IActionResult CreateOrder([FromBody] CreateRazorpayOrderDto dto)
//        {
//            try
//            {
//                var client = new RazorpayClient(_keyId, _keySecret);
//                var amountInPaise = Convert.ToInt32(dto.Amount * 100m);

//                var options = new Dictionary<string, object>
//                {
//                    { "amount", amountInPaise },
//                    { "currency", dto.Currency ?? "INR" },
//                    { "payment_capture", 1 }
//                };

//                var order = client.Order.Create(options);

//                return Ok(new
//                {
//                    order_id = order["id"].ToString(),
//                    amount = order["amount"],
//                    currency = order["currency"],
//                    key = _keyId
//                });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { error = ex.Message });
//            }
//        }

//        [HttpPost("verify-payment")]
//        [Authorize]
//        public IActionResult VerifyPayment([FromBody] VerifyRazorpayPaymentDto dto)
//        {
//            try
//            {
//                var payload = $"{dto.razorpay_order_id}|{dto.razorpay_payment_id}";
//                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_keySecret));
//                var hash = BitConverter.ToString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)))
//                    .Replace("-", "").ToLower();

//                if (hash != dto.razorpay_signature.ToLower())
//                    return BadRequest(new { status = "invalid", message = "Signature mismatch" });

//                return Ok(new { status = "success", message = "Payment verified" });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(500, new { error = ex.Message });
//            }
//        }
//    }
//}



using BiteMeBaby.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RazorpayController : ControllerBase
    {
        private readonly string _keyId;
        private readonly string _keySecret;

        public RazorpayController(IConfiguration configuration)
        {
            _keyId = configuration["Razorpay:KeyId"];
            _keySecret = configuration["Razorpay:KeySecret"];
        }

        [HttpPost("CreateOrder")]
        public IActionResult CreateOrder(CreateRazorpayOrderDto dto)
        {
            try
            {
                var amount = (int)(dto.Amount * 100); // Convert to paise
                var options = new Dictionary<string, object>
                {
                   
                    { "amount", amount },
                    { "currency", "INR" },
                    { "payment_capture", 1}
                };

                var client = new RazorpayClient(_keyId, _keySecret);
                var order = client.Order.Create(options);

                return Ok(new
                {
                    orderId = order["id"].ToString(),
                    amount = dto.Amount,
                    key = _keyId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("VerifyPayment")]
        public IActionResult VerifyPayment([FromBody] VerifyRazorpayPaymentDto dto)
        {
            try
            {
                var payload = $"{dto.RazorpayOrderId}|{dto.RazorpayPaymentId}";
                using var hmac = new HMACSHA256(Encoding.ASCII.GetBytes(_keySecret));
                var hash = BitConverter.ToString(hmac.ComputeHash(Encoding.ASCII.GetBytes(payload)))
                            .Replace("-", "").ToLower();

                if (hash == dto.RazorpaySignature)
                    return Ok(new { message = "Payment Verified" });

                return BadRequest(new { message = "Invalid Signature" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
