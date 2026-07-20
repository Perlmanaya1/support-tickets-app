using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public record TicketUpdateResult(Ticket Ticket, bool StatusChanged, bool ResolutionChanged);
