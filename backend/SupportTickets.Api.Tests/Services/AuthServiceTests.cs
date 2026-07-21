using Microsoft.Extensions.Configuration;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Services;

namespace SupportTickets.Api.Tests.Services;

public class AuthServiceTests
{
    private static IConfiguration MakeConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-signing-key-must-be-at-least-32-bytes-long",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
            })
            .Build();
    }

    [Fact]
    public async Task RegisterAsync_NewUsername_CreatesUser()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository, MakeConfiguration());

        var result = await service.RegisterAsync(new RegisterDto { Username = "alice", Password = "password1" });

        Assert.Equal(RegisterOutcome.Success, result.Outcome);
        Assert.NotNull(await repository.GetByUsernameAsync("alice"));
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_IsRejected()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository, MakeConfiguration());
        await service.RegisterAsync(new RegisterDto { Username = "alice", Password = "password1" });

        var result = await service.RegisterAsync(new RegisterDto { Username = "alice", Password = "different1" });

        Assert.Equal(RegisterOutcome.UsernameTaken, result.Outcome);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_IssuesToken()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository, MakeConfiguration());
        await service.RegisterAsync(new RegisterDto { Username = "alice", Password = "password1" });

        var result = await service.LoginAsync(new LoginDto { Username = "alice", Password = "password1" });

        Assert.Equal(LoginOutcome.Success, result.Outcome);
        Assert.NotNull(result.Response);
        Assert.False(string.IsNullOrWhiteSpace(result.Response!.Token));
        Assert.Equal("alice", result.Response.Username);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_IsRejected()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository, MakeConfiguration());
        await service.RegisterAsync(new RegisterDto { Username = "alice", Password = "password1" });

        var result = await service.LoginAsync(new LoginDto { Username = "alice", Password = "wrongpassword" });

        Assert.Equal(LoginOutcome.InvalidCredentials, result.Outcome);
        Assert.Null(result.Response);
    }

    [Fact]
    public async Task LoginAsync_UnknownUsername_IsRejected()
    {
        var repository = new FakeUserRepository();
        var service = new AuthService(repository, MakeConfiguration());

        var result = await service.LoginAsync(new LoginDto { Username = "nobody", Password = "password1" });

        Assert.Equal(LoginOutcome.InvalidCredentials, result.Outcome);
        Assert.Null(result.Response);
    }
}
