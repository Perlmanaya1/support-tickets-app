using SupportTickets.Api.Entities;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Tests.Services;

public class FakeEmailService : IEmailService
{
    public List<(Ticket Ticket, string TrackingLink)> TicketCreatedCalls { get; } = new();
    public List<Ticket> StatusChangedCalls { get; } = new();
    public List<Ticket> ResolutionChangedCalls { get; } = new();

    public Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink)
    {
        TicketCreatedCalls.Add((ticket, trackingLink));
        return Task.CompletedTask;
    }

    public Task SendStatusChangedEmailAsync(Ticket ticket)
    {
        StatusChangedCalls.Add(ticket);
        return Task.CompletedTask;
    }

    public Task SendResolutionChangedEmailAsync(Ticket ticket)
    {
        ResolutionChangedCalls.Add(ticket);
        return Task.CompletedTask;
    }
}
