using Nous.Domain.Users;

namespace Nous.Application.Ports.Out;

public record AccessToken(string Token, DateTimeOffset ExpiresAt);

public interface ITokenIssuer
{
    AccessToken Issue(User user);
}
