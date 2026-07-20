using SupportTickets.Api.Dtos;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public interface ITicketService
{
    Task<Ticket> CreateAsync(CreateTicketDto dto);

    Task<PagedResultDto<Ticket>> GetTicketsAsync(string? status, string? search, int page, int pageSize);

    Task<Ticket?> GetByIdAsync(Guid id);

    Task<TicketUpdateResult?> UpdateAsync(Guid id, UpdateTicketDto dto);
}
