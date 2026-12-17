using Nous.Application.Ports.Out;
using Nous.Domain.Users;

namespace Nous.Application.Users;

public class GetCurrentUser(IUserRepository users)
{
    public Task<User?> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default) =>
        users.FindByIdAsync(userId, cancellationToken);
}
