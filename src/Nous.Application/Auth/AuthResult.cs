using Nous.Domain.Users;

namespace Nous.Application.Auth;

public record AuthResult(string Token, DateTimeOffset ExpiresAt, User User);
