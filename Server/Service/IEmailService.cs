using RoleBasedAuth.Server.Models;

namespace RoleBasedAuth.Server.Service
{
    public interface IEmailService
    {
        Task<string> SendEmail(RequestDto request);
    }
}