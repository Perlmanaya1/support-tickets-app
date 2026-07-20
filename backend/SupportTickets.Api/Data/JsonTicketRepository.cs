using System.Text.Json;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Data;

public class JsonTicketRepository : ITicketRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private readonly string _datasetPath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonTicketRepository(string datasetPath)
    {
        _datasetPath = datasetPath;
    }

    public async Task<IReadOnlyList<Ticket>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await ReadAllAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Ticket?> GetByIdAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            var tickets = await ReadAllAsync();
            return tickets.FirstOrDefault(t => t.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        await _lock.WaitAsync();
        try
        {
            var tickets = await ReadAllAsync();
            tickets.Add(ticket);
            await WriteAllAsync(tickets);
            return ticket;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Ticket> UpdateAsync(Ticket ticket)
    {
        await _lock.WaitAsync();
        try
        {
            var tickets = await ReadAllAsync();
            var index = tickets.FindIndex(t => t.Id == ticket.Id);
            if (index < 0)
            {
                throw new InvalidOperationException($"Ticket {ticket.Id} not found.");
            }

            tickets[index] = ticket;
            await WriteAllAsync(tickets);
            return ticket;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<Ticket>> ReadAllAsync()
    {
        if (!File.Exists(_datasetPath))
        {
            return new List<Ticket>();
        }

        await using var stream = File.OpenRead(_datasetPath);
        var tickets = await JsonSerializer.DeserializeAsync<List<Ticket>>(stream, SerializerOptions);
        return tickets ?? new List<Ticket>();
    }

    private async Task WriteAllAsync(List<Ticket> tickets)
    {
        await using var stream = File.Create(_datasetPath);
        await JsonSerializer.SerializeAsync(stream, tickets, SerializerOptions);
    }
}
