using SupportTickets.Api.Data;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Entities;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Tests.Services;

public class TicketServiceTests
{
    private static Ticket MakeTicket(
        string name = "Jane Doe",
        string description = "Something is broken and needs fixing.",
        string status = TicketStatus.New,
        DateTime? createdAt = null)
    {
        var timestamp = createdAt ?? DateTime.UtcNow;
        return new Ticket
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = "jane@example.com",
            Description = description,
            Status = status,
            CreatedAt = timestamp,
            UpdatedAt = timestamp,
        };
    }

    private static TicketService MakeService(
        ITicketRepository repository,
        IEmailService? emailService = null,
        IAiSummaryService? aiSummaryService = null)
    {
        return new TicketService(
            repository,
            emailService ?? new FakeEmailService(),
            aiSummaryService ?? new FakeAiSummaryService(),
            "http://localhost:5173");
    }

    [Fact]
    public async Task GetTicketsAsync_FiltersByStatus_ReturnsOnlyMatchingTickets()
    {
        var tickets = new[]
        {
            MakeTicket(status: TicketStatus.New),
            MakeTicket(status: TicketStatus.InProgress),
            MakeTicket(status: TicketStatus.Resolved),
        };
        var service = MakeService(new FakeTicketRepository(tickets));

        var result = await service.GetTicketsAsync(status: TicketStatus.InProgress, search: null, page: 1, pageSize: 10);

        var item = Assert.Single(result.Items);
        Assert.Equal(TicketStatus.InProgress, item.Status);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetTicketsAsync_TextSearch_MatchesNameOrDescriptionCaseInsensitively()
    {
        var tickets = new[]
        {
            MakeTicket(name: "Alice Cooper", description: "Fridge is leaking water."),
            MakeTicket(name: "Bob Jones", description: "The WASHING MACHINE won't drain."),
            MakeTicket(name: "Carol Smith", description: "Dishwasher is noisy."),
        };
        var service = MakeService(new FakeTicketRepository(tickets));

        var byName = await service.GetTicketsAsync(status: null, search: "alice", page: 1, pageSize: 10);
        Assert.Single(byName.Items);
        Assert.Equal("Alice Cooper", byName.Items[0].Name);

        var byDescription = await service.GetTicketsAsync(status: null, search: "washing machine", page: 1, pageSize: 10);
        Assert.Single(byDescription.Items);
        Assert.Equal("Bob Jones", byDescription.Items[0].Name);
    }

    [Fact]
    public async Task GetTicketsAsync_DefaultPageSize_ReturnsUpToTenItems()
    {
        var tickets = Enumerable.Range(0, 15).Select(i => MakeTicket(name: $"Customer {i}")).ToArray();
        var service = MakeService(new FakeTicketRepository(tickets));

        var result = await service.GetTicketsAsync(status: null, search: null, page: 1, pageSize: 10);

        Assert.Equal(10, result.Items.Count);
        Assert.Equal(15, result.TotalCount);
        Assert.Equal(10, result.PageSize);
    }

    [Fact]
    public async Task GetTicketsAsync_LastPartialPage_ReturnsRemainingItems()
    {
        var tickets = Enumerable.Range(0, 15).Select(i => MakeTicket(name: $"Customer {i}")).ToArray();
        var service = MakeService(new FakeTicketRepository(tickets));

        var result = await service.GetTicketsAsync(status: null, search: null, page: 2, pageSize: 10);

        Assert.Equal(5, result.Items.Count);
        Assert.Equal(15, result.TotalCount);
        Assert.Equal(2, result.Page);
    }

    [Fact]
    public async Task GetTicketsAsync_PageBeyondResults_ReturnsEmptyItems()
    {
        var tickets = Enumerable.Range(0, 5).Select(i => MakeTicket(name: $"Customer {i}")).ToArray();
        var service = MakeService(new FakeTicketRepository(tickets));

        var result = await service.GetTicketsAsync(status: null, search: null, page: 99, pageSize: 10);

        Assert.Empty(result.Items);
        Assert.Equal(5, result.TotalCount);
    }

    [Fact]
    public async Task GetTicketsAsync_EmptyDataset_ReturnsEmptyPageWithZeroTotalCount()
    {
        var service = MakeService(new FakeTicketRepository(Array.Empty<Ticket>()));

        var result = await service.GetTicketsAsync(status: null, search: null, page: 1, pageSize: 10);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsTicket()
    {
        var ticket = MakeTicket();
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.GetByIdAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.Id, result!.Id);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        var service = MakeService(new FakeTicketRepository(Array.Empty<Ticket>()));

        var result = await service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_StatusChangedOnly_FlagsStatusChangedButNotResolutionChanged()
    {
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = TicketStatus.InProgress,
            Resolution = ticket.Resolution,
        });

        Assert.NotNull(result);
        Assert.True(result!.StatusChanged);
        Assert.False(result.ResolutionChanged);
        Assert.Equal(TicketStatus.InProgress, result.Ticket.Status);
    }

    [Fact]
    public async Task UpdateAsync_ResolutionChangedOnly_FlagsResolutionChangedButNotStatusChanged()
    {
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = ticket.Status,
            Resolution = "Updated resolution.",
        });

        Assert.NotNull(result);
        Assert.False(result!.StatusChanged);
        Assert.True(result.ResolutionChanged);
        Assert.Equal("Updated resolution.", result.Ticket.Resolution);
    }

    [Fact]
    public async Task UpdateAsync_NothingChanged_FlagsNeitherFieldAsChanged()
    {
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = ticket.Status,
            Resolution = ticket.Resolution,
        });

        Assert.NotNull(result);
        Assert.False(result!.StatusChanged);
        Assert.False(result.ResolutionChanged);
    }

    [Fact]
    public async Task UpdateAsync_BothFieldsChanged_FlagsBothAsChanged()
    {
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = TicketStatus.Closed,
            Resolution = "Updated resolution.",
        });

        Assert.NotNull(result);
        Assert.True(result!.StatusChanged);
        Assert.True(result.ResolutionChanged);
    }

    [Fact]
    public async Task UpdateAsync_UnknownId_ReturnsNull()
    {
        var service = MakeService(new FakeTicketRepository(Array.Empty<Ticket>()));

        var result = await service.UpdateAsync(Guid.NewGuid(), new UpdateTicketDto
        {
            Status = TicketStatus.InProgress,
            Resolution = string.Empty,
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_SetsNewUpdatedAtTimestamp()
    {
        var originalTimestamp = DateTime.UtcNow.AddDays(-1);
        var ticket = MakeTicket(status: TicketStatus.New, createdAt: originalTimestamp);
        var service = MakeService(new FakeTicketRepository(new[] { ticket }));

        var result = await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = TicketStatus.Resolved,
            Resolution = "Fixed it.",
        });

        Assert.NotNull(result);
        Assert.True(result!.Ticket.UpdatedAt > originalTimestamp);
    }

    [Fact]
    public async Task CreateAsync_LogsConfirmationEmailWithTrackingLink()
    {
        var emailService = new FakeEmailService();
        var service = new TicketService(new FakeTicketRepository(Array.Empty<Ticket>()), emailService, new FakeAiSummaryService(), "http://localhost:5173");

        var created = await service.CreateAsync(new CreateTicketDto
        {
            Name = "Jane Doe",
            Email = "jane@example.com",
            Description = "Something is broken and needs fixing.",
        });

        var call = Assert.Single(emailService.TicketCreatedCalls);
        Assert.Equal(created.Id, call.Ticket.Id);
        Assert.Equal($"http://localhost:5173/tickets/{created.Id}", call.TrackingLink);
    }

    [Fact]
    public async Task CreateAsync_AiSummarySucceeds_PopulatesSummaryField()
    {
        var aiSummaryService = new FakeAiSummaryService("Customer reports a broken widget.");
        var service = MakeService(new FakeTicketRepository(Array.Empty<Ticket>()), aiSummaryService: aiSummaryService);

        var created = await service.CreateAsync(new CreateTicketDto
        {
            Name = "Jane Doe",
            Email = "jane@example.com",
            Description = "Something is broken and needs fixing.",
        });

        Assert.Equal("Customer reports a broken widget.", created.Summary);
        Assert.Single(aiSummaryService.Calls);
    }

    [Fact]
    public async Task CreateAsync_AiSummaryFails_TicketStillCreatedWithNullSummary()
    {
        var aiSummaryService = new FakeAiSummaryService(summary: null);
        var service = MakeService(new FakeTicketRepository(Array.Empty<Ticket>()), aiSummaryService: aiSummaryService);

        var created = await service.CreateAsync(new CreateTicketDto
        {
            Name = "Jane Doe",
            Email = "jane@example.com",
            Description = "Something is broken and needs fixing.",
        });

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Null(created.Summary);
    }

    [Fact]
    public async Task UpdateAsync_StatusChangedOnly_SendsOneUpdateEmailFlaggedStatusOnly()
    {
        var emailService = new FakeEmailService();
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = new TicketService(new FakeTicketRepository(new[] { ticket }), emailService, new FakeAiSummaryService(), "http://localhost:5173");

        await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = TicketStatus.InProgress,
            Resolution = ticket.Resolution,
        });

        var call = Assert.Single(emailService.TicketUpdatedCalls);
        Assert.True(call.StatusChanged);
        Assert.False(call.ResolutionChanged);
    }

    [Fact]
    public async Task UpdateAsync_ResolutionChangedOnly_SendsOneUpdateEmailFlaggedResolutionOnly()
    {
        var emailService = new FakeEmailService();
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = new TicketService(new FakeTicketRepository(new[] { ticket }), emailService, new FakeAiSummaryService(), "http://localhost:5173");

        await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = ticket.Status,
            Resolution = "Updated resolution.",
        });

        var call = Assert.Single(emailService.TicketUpdatedCalls);
        Assert.False(call.StatusChanged);
        Assert.True(call.ResolutionChanged);
    }

    [Fact]
    public async Task UpdateAsync_BothFieldsChanged_SendsExactlyOneUpdateEmail()
    {
        var emailService = new FakeEmailService();
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = new TicketService(new FakeTicketRepository(new[] { ticket }), emailService, new FakeAiSummaryService(), "http://localhost:5173");

        await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = TicketStatus.Closed,
            Resolution = "Updated resolution.",
        });

        var call = Assert.Single(emailService.TicketUpdatedCalls);
        Assert.True(call.StatusChanged);
        Assert.True(call.ResolutionChanged);
    }

    [Fact]
    public async Task UpdateAsync_NothingChanged_SendsNoEmail()
    {
        var emailService = new FakeEmailService();
        var ticket = MakeTicket(status: TicketStatus.New);
        ticket.Resolution = "Original resolution.";
        var service = new TicketService(new FakeTicketRepository(new[] { ticket }), emailService, new FakeAiSummaryService(), "http://localhost:5173");

        await service.UpdateAsync(ticket.Id, new UpdateTicketDto
        {
            Status = ticket.Status,
            Resolution = ticket.Resolution,
        });

        Assert.Empty(emailService.TicketUpdatedCalls);
    }
}
