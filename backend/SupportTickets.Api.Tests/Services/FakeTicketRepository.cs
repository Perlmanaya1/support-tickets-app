using SupportTickets.Api.Data;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Tests.Services;

public class FakeTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets;

    public FakeTicketRepository(IEnumerable<Ticket> tickets)
    {
        _tickets = tickets.ToList();
    }

    public Task<IReadOnlyList<Ticket>> GetAllAsync() => Task.FromResult<IReadOnlyList<Ticket>>(_tickets);

    public Task<Ticket?> GetByIdAsync(Guid id) => Task.FromResult(_tickets.FirstOrDefault(t => t.Id == id));

    public Task<Ticket> AddAsync(Ticket ticket)
    {
        _tickets.Add(ticket);
        return Task.FromResult(ticket);
    }

    public Task<Ticket> UpdateAsync(Ticket ticket)
    {
        var index = _tickets.FindIndex(t => t.Id == ticket.Id);
        if (index < 0)
        {
            throw new InvalidOperationException($"Ticket {ticket.Id} not found.");
        }

        _tickets[index] = ticket;
        return Task.FromResult(ticket);
    }
}
