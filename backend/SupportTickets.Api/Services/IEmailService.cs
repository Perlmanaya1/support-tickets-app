using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public interface IEmailService
{
    Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink);

    Task SendStatusChangedEmailAsync(Ticket ticket);

    Task SendResolutionChangedEmailAsync(Ticket ticket);
}
