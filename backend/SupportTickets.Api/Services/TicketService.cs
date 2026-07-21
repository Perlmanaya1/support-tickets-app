using SupportTickets.Api.Data;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly IEmailService _emailService;
    private readonly IAiSummaryService _aiSummaryService;
    private readonly string _frontendBaseUrl;

    public TicketService(
        ITicketRepository repository,
        IEmailService emailService,
        IAiSummaryService aiSummaryService,
        string frontendBaseUrl)
    {
        _repository = repository;
        _emailService = emailService;
        _aiSummaryService = aiSummaryService;
        _frontendBaseUrl = frontendBaseUrl;
    }

    public async Task<Ticket> CreateAsync(CreateTicketDto dto)
    {
        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Description = dto.Description,
            Summary = await _aiSummaryService.GenerateSummaryAsync(dto.Description),
            ImageUrl = null,
            Status = TicketStatus.New,
            Resolution = string.Empty,
            CreatedAt = now,
            UpdatedAt = now,
        };

        var created = await _repository.AddAsync(ticket);
        var trackingLink = $"{_frontendBaseUrl}/tickets/{created.Id}";
        await _emailService.SendTicketCreatedEmailAsync(created, trackingLink);
        return created;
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

        if (statusChanged)
        {
            await _emailService.SendStatusChangedEmailAsync(updated);
        }

        if (resolutionChanged)
        {
            await _emailService.SendResolutionChangedEmailAsync(updated);
        }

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
