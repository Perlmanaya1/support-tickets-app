using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Data;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<Ticket> AddAsync(Ticket ticket);
    Task<Ticket> UpdateAsync(Ticket ticket);
}
