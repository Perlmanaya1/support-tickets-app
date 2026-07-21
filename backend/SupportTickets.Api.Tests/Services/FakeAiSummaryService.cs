using SupportTickets.Api.Services;

namespace SupportTickets.Api.Tests.Services;

public class FakeAiSummaryService : IAiSummaryService
{
    private readonly string? _summary;

    public FakeAiSummaryService(string? summary = null)
    {
        _summary = summary;
    }

    public List<string> Calls { get; } = new();

    public Task<string?> GenerateSummaryAsync(string description)
    {
        Calls.Add(description);
        return Task.FromResult(_summary);
    }
}
