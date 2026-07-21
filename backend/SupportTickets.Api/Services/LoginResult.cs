using SupportTickets.Api.Dtos;

namespace SupportTickets.Api.Services;

public enum LoginOutcome
{
    Success,
    InvalidCredentials,
}

public record LoginResult(LoginOutcome Outcome, AuthResponseDto? Response);
