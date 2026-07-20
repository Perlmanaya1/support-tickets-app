using SupportTickets.Api.Dtos;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Endpoints;

public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets");

        group.MapGet("/", async (string? status, string? search, int? page, int? pageSize, ITicketService ticketService) =>
        {
            var result = await ticketService.GetTicketsAsync(status, search, page ?? 1, pageSize ?? 10);
            return Results.Ok(result);
        });

        group.MapPost("/", async (CreateTicketDto dto, ITicketService ticketService) =>
        {
            if (!dto.TryValidate(out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var ticket = await ticketService.CreateAsync(dto);
            return Results.Created($"/tickets/{ticket.Id}", ticket);
        });

        return app;
    }
}
