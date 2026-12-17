using Nous.Application.Ports.Out;
using Nous.Domain.Common;

namespace Nous.Application.Auth;

public class Login(IUserRepository users, ITokenIssuer tokens)
{
    public async Task<AuthResult> ExecuteAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = string.IsNullOrWhiteSpace(email)
            ? null
            : await users.FindByEmailAsync(email.Trim(), cancellationToken);

        // Mismo error si falla el correo o la contraseña, para no revelar qué correos existen.
        if (user is null || !await users.CheckPasswordAsync(user, password, cancellationToken))
        {
            throw new DomainException("invalid_credentials", "Correo o contraseña incorrectos");
        }

        var token = tokens.Issue(user);
        return new AuthResult(token.Token, token.ExpiresAt, user);
    }
}
