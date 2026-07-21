using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink)
    {
        _logger.LogInformation(
            "[Email] To: {Email} | Subject: We've received your support ticket | Body: Thanks {Name}, we've received your ticket. Track its status here: {TrackingLink}",
            ticket.Email, ticket.Name, trackingLink);
        return Task.CompletedTask;
    }

    public Task SendStatusChangedEmailAsync(Ticket ticket)
    {
        _logger.LogInformation(
            "[Email] To: {Email} | Subject: Your support ticket status has changed | Body: Hi {Name}, your ticket status is now '{Status}'.",
            ticket.Email, ticket.Name, ticket.Status);
        return Task.CompletedTask;
    }

    public Task SendResolutionChangedEmailAsync(Ticket ticket)
    {
        _logger.LogInformation(
            "[Email] To: {Email} | Subject: There's an update on your support ticket | Body: Hi {Name}, here's the latest update: {Resolution}",
            ticket.Email, ticket.Name, ticket.Resolution);
        return Task.CompletedTask;
    }
}
