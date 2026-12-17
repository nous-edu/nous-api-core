using Microsoft.AspNetCore.Identity;

namespace Nous.Adapters.Persistence.Users;

/// <summary>Cuenta que guarda Identity. El dominio no la conoce: trabaja con User.</summary>
public class IdentityAccount : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    public string? City { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
}
