using SupportTickets.Api.Data;
using SupportTickets.Api.Endpoints;
using SupportTickets.Api.Services;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:5173";
        policy.WithOrigins(allowedOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<ITicketRepository>(sp =>
{
    var env = sp.GetRequiredService<IHostEnvironment>();
    var relativePath = builder.Configuration["Storage:DatasetPath"] ?? "../../dataset.json";
    var datasetPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, relativePath));
    return new JsonTicketRepository(datasetPath);
});
builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp => exceptionHandlerApp.Run(async context =>
{
    var problem = Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "An unexpected error occurred.");
    await problem.ExecuteAsync(context);
}));

app.UseCors(FrontendCorsPolicy);

app.MapTicketEndpoints();

app.Run();
