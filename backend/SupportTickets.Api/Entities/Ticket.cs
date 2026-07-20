namespace SupportTickets.Api.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Description { get; set; }
    public string? Summary { get; set; }
    public string? ImageUrl { get; set; }
    public required string Status { get; set; }
    public string Resolution { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
