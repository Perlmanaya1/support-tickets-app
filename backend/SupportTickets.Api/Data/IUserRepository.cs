using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Data;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User> AddAsync(User user);
}
