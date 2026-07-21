using SupportTickets.Api.Entities;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Tests.Services;

public class FakeEmailService : IEmailService
{
    public List<(Ticket Ticket, string TrackingLink)> TicketCreatedCalls { get; } = new();
    public List<(Ticket Ticket, bool StatusChanged, bool ResolutionChanged)> TicketUpdatedCalls { get; } = new();

    public Task SendTicketCreatedEmailAsync(Ticket ticket, string trackingLink)
    {
        TicketCreatedCalls.Add((ticket, trackingLink));
        return Task.CompletedTask;
    }

    public Task SendTicketUpdatedEmailAsync(Ticket ticket, bool statusChanged, bool resolutionChanged)
    {
        TicketUpdatedCalls.Add((ticket, statusChanged, resolutionChanged));
        return Task.CompletedTask;
    }
}
