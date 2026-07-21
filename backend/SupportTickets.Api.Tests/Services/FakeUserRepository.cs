using SupportTickets.Api.Data;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Tests.Services;

public class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users;

    public FakeUserRepository(IEnumerable<User>? users = null)
    {
        _users = users?.ToList() ?? [];
    }

    public Task<User?> GetByUsernameAsync(string username) =>
        Task.FromResult(_users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)));

    public Task<User> AddAsync(User user)
    {
        _users.Add(user);
        return Task.FromResult(user);
    }
}
