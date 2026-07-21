namespace SupportTickets.Api.Services;

public enum RegisterOutcome
{
    Success,
    UsernameTaken,
}

public record RegisterResult(RegisterOutcome Outcome);
