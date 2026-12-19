using JWTDemo.Shared.Models;

namespace RoleBasedAuth.Client.Services
{
    public interface IAuthService
    {
        Task<RegisterResult> Register(RegisterModel registerModel);
        Task<LoginResult> Login(LoginModel loginModel);
        Task Logout();
        Task<RegisterResult> ForgotPassword(ResetPasswordDto model);
        Task<RegisterResult> ResetForgotPassword(ResetPasswordDto model);
    }
}