using SupportTickets.Api.Dtos;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Endpoints;

public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets");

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
