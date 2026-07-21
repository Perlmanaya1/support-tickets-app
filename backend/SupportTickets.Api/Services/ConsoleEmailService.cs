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

    public Task SendTicketUpdatedEmailAsync(Ticket ticket, bool statusChanged, bool resolutionChanged)
    {
        var lines = new List<string> { $"Hi {ticket.Name}, your support ticket has been updated." };

        if (statusChanged)
        {
            lines.Add($"Status: '{ticket.Status}'.");
        }

        if (resolutionChanged)
        {
            lines.Add($"Latest update: {ticket.Resolution}");
        }

        _logger.LogInformation(
            "[Email] To: {Email} | Subject: There's an update on your support ticket | Body: {Body}",
            ticket.Email, string.Join(" ", lines));
        return Task.CompletedTask;
    }
}
