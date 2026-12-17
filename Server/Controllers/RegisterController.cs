using JWTDemo.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoleBasedAuth.Shared.Models;

namespace RoleBasedAuth.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        public RegisterController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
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

            // Also Assign "Admin" role for emails starting with "admin" (demo logic)

            if (newUser.Email!.StartsWith("admin", StringComparison.OrdinalIgnoreCase))
            {
                await _userManager.AddToRoleAsync(newUser, "Admin");
            }
            return Ok(new RegisterResult { Successful = true });

        }
    }

}
    

