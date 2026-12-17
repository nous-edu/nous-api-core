using Microsoft.AspNetCore.Identity;
using Nous.Application.Ports.Out;
using Nous.Domain.Common;
using Nous.Domain.Users;

namespace Nous.Adapters.Persistence.Users;

public class IdentityUserRepository(UserManager<IdentityAccount> userManager, NousDbContext context) : IUserRepository
{
    public async Task CreateAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        var account = new IdentityAccount
        {
            Id = user.Id,
            UserName = user.Email,
            Email = user.Email,
            FullName = user.FullName,
            City = user.City,
            CreatedAtUtc = user.CreatedAtUtc
        };

        // La cuenta y su rol se guardan juntos o no se guarda nada.
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        EnsureSucceeded(await userManager.CreateAsync(account, password));
        EnsureSucceeded(await userManager.AddToRoleAsync(account, user.Role.ToString()));
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await ToDomainAsync(await userManager.FindByIdAsync(id.ToString()));

    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await ToDomainAsync(await userManager.FindByEmailAsync(email));

    public async Task<bool> CheckPasswordAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        var account = await userManager.FindByIdAsync(user.Id.ToString());
        return account is not null && await userManager.CheckPasswordAsync(account, password);
    }

    private async Task<User?> ToDomainAsync(IdentityAccount? account)
    {
        if (account is null)
        {
            return null;
        }

        var roles = await userManager.GetRolesAsync(account);
        return User.Restore(
            account.Id,
            account.Email!,
            account.FullName,
            Enum.Parse<Role>(roles.Single()),
            account.CreatedAtUtc,
            account.City);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            throw new DomainException("email_already_registered", "Ya existe una cuenta con ese correo");
        }

        var title = result.Errors.Any(e => e.Code.StartsWith("Password", StringComparison.Ordinal))
            ? "La contraseña debe tener mínimo 8 caracteres, con mayúscula, minúscula y número"
            : "Datos inválidos";
        throw new DomainException("validation_error", title);
    }
}
