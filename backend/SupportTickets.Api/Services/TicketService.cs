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

    public Task<Ticket?> GetByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<TicketUpdateResult?> UpdateAsync(Guid id, UpdateTicketDto dto)
    {
        var ticket = await _repository.GetByIdAsync(id);
        if (ticket is null)
        {
            return null;
        }

        var statusChanged = !string.Equals(ticket.Status, dto.Status, StringComparison.Ordinal);
        var resolutionChanged = !string.Equals(ticket.Resolution, dto.Resolution, StringComparison.Ordinal);

        ticket.Status = dto.Status;
        ticket.Resolution = dto.Resolution;
        ticket.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(ticket);
        return new TicketUpdateResult(updated, statusChanged, resolutionChanged);
    }

    public async Task<PagedResultDto<Ticket>> GetTicketsAsync(string? status, string? search, int page, int pageSize)
    {
        var tickets = await _repository.GetAllAsync();

        IEnumerable<Ticket> filtered = tickets.OrderByDescending(t => t.CreatedAt);

        if (!string.IsNullOrWhiteSpace(status))
        {
            filtered = filtered.Where(t => string.Equals(t.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            filtered = filtered.Where(t =>
                t.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var filteredList = filtered.ToList();
        var effectivePage = page < 1 ? 1 : page;
        var effectivePageSize = pageSize < 1 ? 10 : pageSize;

        var items = filteredList
            .Skip((effectivePage - 1) * effectivePageSize)
            .Take(effectivePageSize)
            .ToList();

        return new PagedResultDto<Ticket>
        {
            Items = items,
            TotalCount = filteredList.Count,
            Page = effectivePage,
            PageSize = effectivePageSize,
        };
    }
}
