using Microsoft.EntityFrameworkCore;
using Nous.Adapters.Persistence.Configurations.Universities;
using Nous.Application.Ports.Out;
using Nous.Domain.Common;
using Nous.Domain.Universities;
using Npgsql;

namespace Nous.Adapters.Persistence.Repositories.Universities;

/// <summary>Implementación de <see cref="IUniversityRepository"/> con EF Core sobre PostgreSQL.</summary>
public sealed class EfUniversityRepository(NousDbContext db) : IUniversityRepository
{
    private DbSet<University> Universities => db.Set<University>();

    public Task<bool> ExistsByNitAsync(string nit, CancellationToken ct)
    {
        var normalizedNit = University.NormalizeNit(nit);
        return Universities.AsNoTracking().AnyAsync(u => u.Nit == normalizedNit, ct);
    }

    public async Task AddAsync(University university, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(university);

        Universities.Add(university);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex, UniversityConfiguration.NitUniqueIndexName))
        {
            // Dos registros simultáneos con el mismo NIT: el índice único gana la carrera.
            db.Entry(university).State = EntityState.Detached;
            throw new DomainException("university_nit_already_registered", "Ya existe una universidad registrada con este NIT.");
        }
    }

    public Task<University?> GetApprovedByIdAsync(Guid id, CancellationToken ct) =>
        Universities.AsNoTracking()
            .WherePubliclyVisible()
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    private static bool IsUniqueViolation(DbUpdateException ex, string constraintName) =>
        ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres
        && postgres.ConstraintName == constraintName;
}
