using JWTDemo.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using RoleBasedAuth.Server.Models;
using RoleBasedAuth.Server.Service;
using System.Text;
//using JWTDemo.Shared.Models;

namespace RoleBasedAuth.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public RegisterController(
            UserManager<IdentityUser> userManager,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] RegisterModel model)
        {
            var newUser = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(newUser, model.Password!);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(x => x.Description);
                return Ok(new RegisterResult { Successful = false, Errors = errors });
            }

            // Always assign base "User" role
            await _userManager.AddToRoleAsync(newUser, "User");

            // Also assign "Admin" role for emails starting with "admin" (demo logic)
            if (newUser.Email!.StartsWith("admin", StringComparison.OrdinalIgnoreCase))
            {
                await _userManager.AddToRoleAsync(newUser, "Admin");
            }

            // Generate and Base64Url-encode the email confirmation token
            var confirmEmailToken = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
            var encodedToken = Encoding.UTF8.GetBytes(confirmEmailToken);
            var validEmailToken = WebEncoders.Base64UrlEncode(encodedToken);

            // Build confirmation link pointing to ConfirmEmail below
            var url = $"{_configuration["AppUrl"]}/api/register/confirmemail?userId={newUser.Id}&token={validEmailToken}";

            // Send the confirmation email
            var emailRequest = new RequestDto
            {
                To = newUser.Email,
                Subject = "Confirm your email account",
                Message = $"<h1>Welcome!</h1><p>Please confirm your email by <a href='{url}'>clicking here</a>.</p>"
            };

            var mailResult = await _emailService.SendEmail(emailRequest);
            if (mailResult.Contains("Mail Sent"))
            {
                return Ok(new RegisterResult { Successful = true });
            }

            return Ok(new RegisterResult
            {
                Successful = false,
                Errors = new[] { "Failed to send confirmation email: " + mailResult }
            });
        }

        [HttpGet("confirmemail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return BadRequest("Invalid email confirmation request.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            // Decode the Base64Url token back to its original string
            var decodedTokenBytes = WebEncoders.Base64UrlDecode(token);
            var normalToken = Encoding.UTF8.GetString(decodedTokenBytes);

            var result = await _userManager.ConfirmEmailAsync(user, normalToken);
            if (result.Succeeded)
            {
                return Redirect($"{_configuration["AppUrl"]}/login");
            }

            return BadRequest("Email confirmation failed.");
        }
    }
}