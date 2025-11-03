using BiteMeBaby.Data;
using BiteMeBaby.Models;
using BiteMeBaby.Models.DTO;
using BiteMeBaby.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace BiteMeBaby.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly UserDbContext _context;
        private readonly MailService _mailService;
        private readonly IConfiguration _configuration;

        private const int OtpLength = 6;
        private static readonly TimeSpan OtpValidity = TimeSpan.FromMinutes(10);
        private const int MaxOtpAttempts = 5;
        //private const int MaxOtpRequestsPerHour = 5;

        public AuthenticationController(UserDbContext context, MailService mailService, IConfiguration configuration)
        {
            _context = context;
            _mailService = mailService;
            _configuration = configuration;
        }

        // Request OTP
        [HttpPost("RequestOtp")]
        public async Task<IActionResult> RequestOtp(EmailRequestDto dto)
        {
            string email = dto.Email;
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required");

            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
                return BadRequest("Invalid email format");

            var userExists = await _context.Users.AnyAsync(u => u.Email == email);
            if (userExists)
                return BadRequest("Email already registered. Please login.");

            //var oneHourAgo = DateTime.UtcNow.AddHours(-1);
            //var recentRequestsCount = await _context.EmailVerifications
            //    .Where(ev => ev.Email == email && ev.Date_Time >= oneHourAgo)
            //    .CountAsync();
            //if (recentRequestsCount >= MaxOtpRequestsPerHour)
            //    return BadRequest("Too many OTP requests recently. Try again later.");

            // Generate OTP
            var rng = new Random();
            var otp = string.Join("", Enumerable.Range(0, OtpLength).Select(_ => rng.Next(0, 10)));

            var otpHash = BCrypt.Net.BCrypt.HashPassword(otp);
            var verification = new EmailVerification
            {
                Email = email,
                OtpHash = otpHash,
                ExpiresAtUtc = DateTime.UtcNow.Add(OtpValidity),
                Used = false,
                Attempts = 0,
                Date_Time = DateTime.UtcNow
            };

            _context.EmailVerifications.Add(verification);
            await _context.SaveChangesAsync();

            // Start Send OTP via Email with professional HTML template
            // Company info
            string companyName = "AllDayEats";
            string subject = $"Your {companyName} Registration OTP Code";
            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>{subject}</title>
    <style>
        body {{
            font-family: 'Segoe UI', Arial, sans-serif;
            background-color: #f9fafc;
            color: #333;
            padding: 0;
            margin: 0;
        }}
        .container {{
            max-width: 600px;
            margin: 40px auto;
            background-color: #ffffff;
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.1);
            padding: 30px;
        }}
        .header {{
            text-align: center;
            padding-bottom: 20px;
            border-bottom: 1px solid #eee;
        }}
        .header h1 {{
            color: #2a9d8f;
            font-size: 26px;
        }}
        .content {{
            padding: 20px 0;
        }}
        .otp-code {{
            display: inline-block;
            background-color: #2a9d8f;
            color: white;
            font-weight: bold;
            letter-spacing: 3px;
            font-size: 24px;
            border-radius: 5px;
            padding: 10px 20px;
            margin: 20px 0;
        }}
        .footer {{
            text-align: center;
            font-size: 12px;
            color: #888;
            margin-top: 30px;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{companyName}</h1>
        </div>
        <div class='content'>
            <p>Hi there,</p>
            <p>Welcome to <b>{companyName}</b>! To complete your registration, please verify your email address using the One-Time Password (OTP) below.</p>
            <div class='otp-code'>{otp}</div>
            <p>This OTP is valid for <b>{OtpValidity.TotalMinutes} minutes</b>.</p>
            <p>If you did not initiate this request, please ignore this email.</p>
            <p>We’re excited to have you join us!</p>
            <p>Best regards,<br><b>{companyName} </b></p>
        </div>
        <div class='footer'>
            <p>&copy; {DateTime.UtcNow.Year} {companyName}. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
            // End Send OTP via Email with professional HTML template



            //var subject = "AllDayEats OTP Code";
            //var html = $@"
            //    <p>Your OTP code is: <strong>{otp}</strong></p>
            //    <p>It expires in {OtpValidity.TotalMinutes} minutes.</p>";

            try
            {
                await _mailService.SendEmailAsync(email, subject, html);
                return Ok(new { message = "OTP sent successfully!" });
            }
            catch (Exception ex)
            {
                _context.EmailVerifications.Remove(verification);
                await _context.SaveChangesAsync();
                return StatusCode(500, "Failed to send OTP: " + ex.Message);
            }
        }

        //Verify OTP and Register
        [HttpPost("VerifyOtpAndRegister")]
        public async Task<IActionResult> VerifyOtpAndRegister(RegisterWithOtpDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already registered.");

            var verification = await _context.EmailVerifications
                .Where(ev => ev.Email == dto.Email && !ev.Used)
                .OrderByDescending(ev => ev.Date_Time)
                .FirstOrDefaultAsync();

            if (verification == null)
                return BadRequest("No OTP requested for this email.");

            if (DateTime.UtcNow > verification.ExpiresAtUtc)
                return BadRequest("OTP expired. Please request a new one.");

            verification.Attempts++;
            if (verification.Attempts > MaxOtpAttempts)
            {
                await _context.SaveChangesAsync();
                return BadRequest("Too many attempts. Request a new OTP.");
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Otp, verification.OtpHash);
            if (!isValid)
            {
                await _context.SaveChangesAsync();
                return BadRequest("Invalid OTP.");
            }

            verification.Used = true;
            await _context.SaveChangesAsync();

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = hashedPassword,
                IsAdmin = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }

        // Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return Unauthorized("Invalid email");

            bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!isPasswordCorrect)
                return Unauthorized("Invalid password");

            var token = GenerateJwtToken(user);
            return Ok(new { token , Message = "Login successful" });
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim("userid", user.Id.ToString()),
                new Claim("username", user.Name),
                new Claim("email", user.Email),
                new Claim("isAdmin", user.IsAdmin.ToString()),
                new Claim("isLoggedIn", "true"),
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        // Forgot Password - Request OTP
        [HttpPost("ForgotPasswordRequestOtp")]
        public async Task<IActionResult> ForgotPasswordRequestOtp(EmailRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return BadRequest("No account found with this email.");

            // Generate OTP
            var rng = new Random();
            var otp = string.Join("", Enumerable.Range(0, 6).Select(_ => rng.Next(0, 10)));

            var otpHash = BCrypt.Net.BCrypt.HashPassword(otp);
            var verification = new EmailVerification
            {
                Email = dto.Email,
                OtpHash = otpHash,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10),
                Used = false,
                Attempts = 0,
                Date_Time = DateTime.UtcNow
            };

            _context.EmailVerifications.Add(verification);
            await _context.SaveChangesAsync();


                                                // Start Send OTP via Email with professional HTML template
            // Company info
            string companyName = "AllDayEats";
            string userName = user.Name ?? "Valued Customer";
            // Professional HTML email template if not use comment and used in below the textual html
            string subject = $"Your {companyName} Password Reset OTP";
            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>{subject}</title>
    <style>
        body {{
            font-family: 'Segoe UI', Arial, sans-serif;
            background-color: #f9fafc;
            color: #333;
            padding: 0;
            margin: 0;
        }}
        .container {{
            max-width: 600px;
            margin: 40px auto;
            background-color: #ffffff;
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.1);
            padding: 30px;
        }}
        .header {{
            text-align: center;
            padding-bottom: 20px;
            border-bottom: 1px solid #eee;
        }}
        .header h1 {{
            color: #2a9d8f;
            font-size: 24px;
        }}
        .content {{
            padding: 20px 0;
        }}
        .otp-code {{
            display: inline-block;
            background-color: #2a9d8f;
            color: white;
            font-weight: bold;
            letter-spacing: 3px;
            font-size: 24px;
            border-radius: 5px;
            padding: 10px 20px;
            margin: 20px 0;
        }}
        .footer {{
            text-align: center;
            font-size: 12px;
            color: #888;
            margin-top: 30px;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{companyName}</h1>
        </div>
        <div class='content'>
            <p>Hi <b>{userName}</b>,</p>
            <p>We received a request to reset your password for your {companyName} account.</p>
            <p>Your One-Time Password (OTP) is:</p>
            <div class='otp-code'>{otp}</div>
            <p>This OTP will expire in <b>10 minutes</b>. Please do not share this code with anyone for security reasons.</p>
            <p>If you did not request this password reset, you can safely ignore this email.</p>
            <p>Best regards,<br><b>{companyName}</b></p>
        </div>
        <div class='footer'>
            <p>&copy; {DateTime.UtcNow.Year} {companyName}. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
                                                // End Send OTP via Email with professional HTML template


            //var subject = "Password Reset OTP - AllDayEats";
            //var html = $"<p>Your OTP for password reset is <b>{otp}</b>. It expires in 10 minutes.</p>";

            try
            {
                await _mailService.SendEmailAsync(dto.Email, subject, html);
                return Ok(new { message = "OTP sent to your email." });
            }
            catch (Exception ex)
            {
                _context.EmailVerifications.Remove(verification);
                await _context.SaveChangesAsync();
                return StatusCode(500, "Error sending OTP: " + ex.Message);
            }
        }


        // Verify OTP and Reset Password
        [HttpPost("VerifyForgotPasswordOtp")]
        public async Task<IActionResult> VerifyForgotPasswordOtp(VerifyOtpDto dto)
        {
            var verification = await _context.EmailVerifications
                .Where(ev => ev.Email == dto.Email && !ev.Used)
                .OrderByDescending(ev => ev.Date_Time)
                .FirstOrDefaultAsync();

            if (verification == null)
                return BadRequest("No OTP found for this email.");

            if (DateTime.UtcNow > verification.ExpiresAtUtc)
                return BadRequest("OTP expired. Please request a new one.");

            verification.Attempts++;
            if (verification.Attempts > 5)
            {
                await _context.SaveChangesAsync();
                return BadRequest("Too many attempts. Request new OTP.");
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Otp, verification.OtpHash);
            if (!isValid)
            {
                await _context.SaveChangesAsync();
                return BadRequest("Invalid OTP.");
            }

            verification.Used = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "OTP verified successfully!" });
        }


        // Reset Password
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                return BadRequest("Passwords do not match.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return BadRequest("User not found.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password reset successfully!" });
        }

    }
}
   
   


