using SupportTickets.Api.Dtos;

namespace SupportTickets.Api.Services;

public interface IAuthService
{
    Task<RegisterResult> RegisterAsync(RegisterDto dto);
    Task<LoginResult> LoginAsync(LoginDto dto);
}
