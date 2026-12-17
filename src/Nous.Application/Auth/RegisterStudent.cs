using Nous.Application.Ports.Out;
using Nous.Domain.Common;
using Nous.Domain.Users;

namespace Nous.Application.Auth;

public class RegisterStudent(IUserRepository users, ITokenIssuer tokens, IClock clock)
{
    public async Task<AuthResult> ExecuteAsync(
        string email,
        string password,
        string fullName,
        string? city = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("validation_error", "El correo, la contraseña y el nombre son obligatorios");
        }

        if (await users.FindByEmailAsync(email.Trim(), cancellationToken) is not null)
        {
            throw new DomainException("email_already_registered", "Ya existe una cuenta con ese correo");
        }

        // El registro público siempre crea estudiantes: el rol no lo elige el cliente.
        var user = new User(email, fullName, Role.Student, clock.UtcNow, city);
        await users.CreateAsync(user, password, cancellationToken);

        var token = tokens.Issue(user);
        return new AuthResult(token.Token, token.ExpiresAt, user);
    }
}
