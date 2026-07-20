using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Data;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> GetAllAsync();
    Task<Ticket> AddAsync(Ticket ticket);
}
