using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using SupportTickets.Api.Data;
using SupportTickets.Api.Endpoints;
using SupportTickets.Api.Services;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
        };
    });
builder.Services.AddAuthorization();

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
var emailProvider = builder.Configuration["Email:Provider"] ?? "Console";
if (string.Equals(emailProvider, "Smtp", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddSingleton<IEmailService, SmtpEmailService>();
}
else
{
    builder.Services.AddSingleton<IEmailService, ConsoleEmailService>();
}
builder.Services.AddHttpClient<IAiSummaryService, GeminiSummaryService>();
builder.Services.AddScoped<ITicketService>(sp =>
{
    var frontendBaseUrl = builder.Configuration["Frontend:BaseUrl"] ?? "http://localhost:5173";
    return new TicketService(
        sp.GetRequiredService<ITicketRepository>(),
        sp.GetRequiredService<IEmailService>(),
        sp.GetRequiredService<IAiSummaryService>(),
        frontendBaseUrl);
});

builder.Services.AddSingleton<IUserRepository>(sp =>
{
    var env = sp.GetRequiredService<IHostEnvironment>();
    var relativePath = builder.Configuration["Storage:UsersPath"] ?? "../../users.json";
    var usersPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, relativePath));
    return new JsonUserRepository(usersPath);
});
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

app.UseExceptionHandler(exceptionHandlerApp => exceptionHandlerApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

    if (exception is BadHttpRequestException or JsonException)
    {
        var badRequestProblem = Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "The request body is missing or contains invalid JSON.");
        await badRequestProblem.ExecuteAsync(context);
        return;
    }

    var problem = Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "An unexpected error occurred.");
    await problem.ExecuteAsync(context);
}));

app.UseCors(FrontendCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapTicketEndpoints();
app.MapAuthEndpoints();

app.Run();
