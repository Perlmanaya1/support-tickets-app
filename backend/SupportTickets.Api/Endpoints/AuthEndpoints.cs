using SupportTickets.Api.Dtos;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", async (RegisterDto dto, IAuthService authService) =>
        {
            if (!dto.TryValidate(out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var result = await authService.RegisterAsync(dto);
            if (result.Outcome == RegisterOutcome.UsernameTaken)
            {
                return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Username is already taken.");
            }

            return Results.Created();
        });

        group.MapPost("/login", async (LoginDto dto, IAuthService authService) =>
        {
            if (!dto.TryValidate(out var errors))
            {
                return Results.ValidationProblem(errors);
            }

            var result = await authService.LoginAsync(dto);
            if (result.Outcome == LoginOutcome.InvalidCredentials)
            {
                return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid username or password.");
            }

            return Results.Ok(result.Response);
        });

        return app;
    }
}
