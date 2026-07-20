using SupportTickets.Api.Data;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public Task<Ticket> CreateAsync(CreateTicketDto dto)
    {
        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Description = dto.Description,
            Summary = null,
            ImageUrl = null,
            Status = TicketStatus.New,
            Resolution = string.Empty,
            CreatedAt = now,
            UpdatedAt = now,
        };

        return _repository.AddAsync(ticket);
    }
}
