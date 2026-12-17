using Nous.Application.Ports.Out;
using Nous.Domain.Users;

namespace Nous.Application.Tests.Auth;

internal class FakeUserRepository : IUserRepository
{
    private readonly List<(User User, string Password)> _users = [];

    public Task CreateAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        _users.Add((user, password));
        return Task.CompletedTask;
    }

    public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Select(u => u.User).FirstOrDefault(u => u.Id == id));

    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Select(u => u.User)
            .FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default) =>
        Task.FromResult(_users.Any(u => u.User.Id == user.Id && u.Password == password));
}

internal class FakeTokenIssuer : ITokenIssuer
{
    public AccessToken Issue(User user) => new($"token-{user.Id}", DateTimeOffset.UnixEpoch.AddHours(8));
}

internal class FakeClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UnixEpoch;
}
