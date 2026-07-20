using System.ComponentModel.DataAnnotations;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Dtos;

public class UpdateTicketDto
{
    [Required]
    [AllowedValues(TicketStatus.New, TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed)]
    public string Status { get; set; } = string.Empty;

    public string Resolution { get; set; } = string.Empty;
}
