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

        group.MapGet("/{id:guid}", async (Guid id, ITicketService ticketService) =>
        {
            var ticket = await ticketService.GetByIdAsync(id);
            if (ticket is null)
            {
                return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Ticket not found.");
            }

            return Results.Ok(ticket);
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

        group.MapPut("/{id:guid}", async (Guid id, UpdateTicketDto dto, ITicketService ticketService) =>
        {
            if (!dto.TryValidate(out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var result = await ticketService.UpdateAsync(id, dto);
            if (result is null)
            {
                return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Ticket not found.");
            }

            return Results.Ok(result.Ticket);
        }).RequireAuthorization();

        return app;
    }
}
