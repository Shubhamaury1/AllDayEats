using BiteMeBaby.Models;
using BiteMeBaby.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactFormController : ControllerBase
    {
        private readonly MailService _mailService;
        private readonly MailSettings _mailSettings;

        public ContactFormController(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
            _mailService = new MailService(mailSettings);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] ContactForm contactForm)
        {
            try
            {
                string subject = $"New Contact Form Submission from {contactForm.Name}";
                string htmlBody = $"<p><strong>Name:</strong> {contactForm.Name}</p>" +
                                  $"<p><strong>Email:</strong> {contactForm.Email}</p>" +
                                  $"<p><strong>Message:</strong> {contactForm.Message}</p>";

                await _mailService.SendEmailAsync(_mailSettings.Mail, subject, htmlBody);
                return Ok(new { success = true, message = "Email sent successfully!" });
            }
            catch (Exception err)
            {
                return BadRequest(new { success = false, message = err.Message });
            }
        }
    }
}