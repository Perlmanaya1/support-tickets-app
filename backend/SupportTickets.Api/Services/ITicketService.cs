using SupportTickets.Api.Dtos;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public interface ITicketService
{
    Task<Ticket> CreateAsync(CreateTicketDto dto);
}
