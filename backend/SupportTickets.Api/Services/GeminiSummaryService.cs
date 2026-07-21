using System.Text;
using System.Text.Json;

namespace SupportTickets.Api.Services;

public class GeminiSummaryService : IAiSummaryService
{
    private const string Model = "gemini-flash-lite-latest";
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(5);

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GeminiSummaryService> _logger;

    public GeminiSummaryService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiSummaryService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string?> GenerateSummaryAsync(string description)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogInformation("Gemini:ApiKey is not configured; skipping AI summary generation.");
            return null;
        }

        try
        {
            using var cts = new CancellationTokenSource(RequestTimeout);

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"Summarize this support ticket description in one short sentence:\n\n{description}" },
                        },
                    },
                },
                generationConfig = new
                {
                    thinkingConfig = new { thinkingBudget = 0 },
                },
            };

            using var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var requestUri = $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent?key={apiKey}";

            using var response = await _httpClient.PostAsync(requestUri, content, cts.Token);
            response.EnsureSuccessStatusCode();

            await using var responseStream = await response.Content.ReadAsStreamAsync(cts.Token);
            using var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cts.Token);

            var summary = document.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return summary?.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to generate AI summary; continuing without one.");
            return null;
        }
    }
}
