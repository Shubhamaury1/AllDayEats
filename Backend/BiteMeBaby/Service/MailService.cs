//using BiteMeBaby.Models;
//using MailKit.Net.Smtp;
//using MailKit.Security;
//using MimeKit;
//using Microsoft.Extensions.Options;

//namespace BiteMeBaby.Services
//{
//    public class MailService
//    {
//        private readonly MailSettings _mailSettings;

//        public MailService(IOptions<MailSettings> mailSettings)
//        {
//            _mailSettings = mailSettings.Value;
//        }

//        public async Task SendEmailAsync(ContactForm contact)
//        {
//            var email = new MimeMessage();
//            email.Sender = MailboxAddress.Parse(_mailSettings.Mail);
//            email.To.Add(MailboxAddress.Parse(_mailSettings.Mail)); 
//            email.Subject = $"New Contact Message from {contact.Name}";

//            var bodyBuilder = new BodyBuilder
//            {
//                HtmlBody = $@"
//                    <h3>New Contact Message</h3>
//                    <p><strong>Name:</strong> {contact.Name}</p>
//                    <p><strong>Email:</strong> {contact.Email}</p>
//                    <p><strong>Message:</strong><br/>{contact.Message}</p>"
//            };

//            email.Body = bodyBuilder.ToMessageBody();

//            using var smtp = new SmtpClient();
//            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
//            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
//            await smtp.SendAsync(email);
//            await smtp.DisconnectAsync(true);
//        }
//    }
//}




//use otp to login
using BiteMeBaby.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Options;

namespace BiteMeBaby.Services
{
    public class MailService
    {
        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var email = new MimeMessage();
            email.Sender = MailboxAddress.Parse(_mailSettings.Mail);
            email.From.Add(new MailboxAddress(_mailSettings.UserName, _mailSettings.Mail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlBody };
            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Mail, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}

