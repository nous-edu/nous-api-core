using Nous.Domain.Common;

namespace Nous.Domain.Users;

public class User(
    string email,
    string fullName,
    Role role,
    DateTimeOffset createdAtUtc,
    string? city = null) : Entity
{
    public string Email { get; private set; } = email.Trim();

    public string FullName { get; private set; } = fullName.Trim();

    public Role Role { get; private set; } = role;

    public string? City { get; private set; } = string.IsNullOrWhiteSpace(city) ? null : city.Trim();

    public DateTimeOffset CreatedAtUtc { get; private set; } = createdAtUtc.ToUniversalTime();
}
