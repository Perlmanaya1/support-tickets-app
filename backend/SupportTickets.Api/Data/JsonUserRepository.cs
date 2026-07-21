using System.Text.Json;
using SupportTickets.Api.Entities;

namespace SupportTickets.Api.Data;

public class JsonUserRepository : IUserRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    private readonly string _usersPath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonUserRepository(string usersPath)
    {
        _usersPath = usersPath;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        await _lock.WaitAsync();
        try
        {
            var users = await ReadAllAsync();
            return users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<User> AddAsync(User user)
    {
        await _lock.WaitAsync();
        try
        {
            var users = await ReadAllAsync();
            users.Add(user);
            await WriteAllAsync(users);
            return user;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<User>> ReadAllAsync()
    {
        if (!File.Exists(_usersPath))
        {
            return new List<User>();
        }

        await using var stream = File.OpenRead(_usersPath);
        var users = await JsonSerializer.DeserializeAsync<List<User>>(stream, SerializerOptions);
        return users ?? new List<User>();
    }

    private async Task WriteAllAsync(List<User> users)
    {
        await using var stream = File.Create(_usersPath);
        await JsonSerializer.SerializeAsync(stream, users, SerializerOptions);
    }
}
