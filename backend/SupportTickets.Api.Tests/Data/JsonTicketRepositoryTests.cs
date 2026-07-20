using SupportTickets.Api.Data;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Tests.Data;

public class JsonTicketRepositoryTests : IDisposable
{
    private readonly string _tempFilePath = Path.Combine(Path.GetTempPath(), $"tickets-{Guid.NewGuid()}.json");

    [Fact]
    public async Task AddAsync_ThenGetAllAsync_RoundTripsTheTicket()
    {
        var repository = new JsonTicketRepository(_tempFilePath);
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane@example.com",
            Description = "Something is broken and needs fixing.",
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        await repository.AddAsync(ticket);

        var reloadedRepository = new JsonTicketRepository(_tempFilePath);
        var tickets = await reloadedRepository.GetAllAsync();

        var persisted = Assert.Single(tickets);
        Assert.Equal(ticket.Id, persisted.Id);
        Assert.Equal(ticket.Name, persisted.Name);
        Assert.Equal(ticket.Email, persisted.Email);
        Assert.Equal(ticket.Description, persisted.Description);
        Assert.Equal(ticket.Status, persisted.Status);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        var repository = new JsonTicketRepository(_tempFilePath);

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_ReturnsTheTicket()
    {
        var repository = new JsonTicketRepository(_tempFilePath);
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane@example.com",
            Description = "Something is broken and needs fixing.",
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        await repository.AddAsync(ticket);

        var result = await repository.GetByIdAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.Id, result!.Id);
    }

    [Fact]
    public async Task AddAsync_CalledConcurrently_PersistsEveryTicketWithoutCorruption()
    {
        var repository = new JsonTicketRepository(_tempFilePath);
        const int concurrentWrites = 25;

        var tasks = Enumerable.Range(0, concurrentWrites).Select(_ => repository.AddAsync(new Ticket
        {
            Id = Guid.NewGuid(),
            Name = "Concurrent Writer",
            Email = "writer@example.com",
            Description = "Testing concurrent writes to the JSON file.",
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        }));

        await Task.WhenAll(tasks);

        var tickets = await repository.GetAllAsync();

        Assert.Equal(concurrentWrites, tickets.Count);
        Assert.Equal(concurrentWrites, tickets.Select(t => t.Id).Distinct().Count());
    }

    public void Dispose()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }
}
