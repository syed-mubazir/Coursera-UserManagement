using System.Collections.Concurrent;
using UserManagementApi.Models;

namespace UserManagementApi.Services;

public class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, UserDto> _users = new();
    private int _nextId;

    public InMemoryUserService()
    {
        var initial = new UserDto(
            Interlocked.Increment(ref _nextId),
            "Alice Johnson",
            "alice@example.com",
            "Admin",
            DateTime.UtcNow
        );
        _users[initial.Id] = initial;
    }

    public IEnumerable<UserDto> GetAll() =>
        _users.Values.OrderBy(u => u.Id);

    public UserDto? GetById(int id) =>
        _users.TryGetValue(id, out var user) ? user : null;

    public (UserDto? User, string? Error) Create(CreateUserRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (_users.Values.Any(u => u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)))
        {
            return (null, "A user with this email already exists.");
        }

        var id = Interlocked.Increment(ref _nextId);
        var user = new UserDto(
            id,
            request.Name.Trim(),
            normalizedEmail,
            request.Role.Trim(),
            DateTime.UtcNow
        );

        _users[id] = user;
        return (user, null);
    }

    public (UserDto? User, string? Error, bool NotFound) Update(int id, UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var existing))
        {
            return (null, null, true);
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var duplicateEmail = _users.Values.Any(u =>
            u.Id != id && u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase));

        if (duplicateEmail)
        {
            return (null, "Another user with this email already exists.", false);
        }

        var updated = existing with
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Role = request.Role.Trim()
        };

        _users[id] = updated;
        return (updated, null, false);
    }

    public bool Delete(int id) =>
        _users.TryRemove(id, out _);
}