using Nous.Domain.Users;

namespace Nous.Application.Ports.Out;

public interface IUserRepository
{
    /// <summary>Crea el usuario con su contraseña. El adaptador se encarga de guardar solo el hash.</summary>
    Task CreateAsync(User user, string password, CancellationToken cancellationToken = default);

    Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default);
}
