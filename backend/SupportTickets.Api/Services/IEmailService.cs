using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public interface IEmailService
{
    Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink);

    Task SendTicketUpdatedEmailAsync(Ticket ticket, bool statusChanged, bool resolutionChanged);
}
