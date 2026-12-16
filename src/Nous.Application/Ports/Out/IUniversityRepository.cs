using Nous.Domain.Universities;

namespace Nous.Application.Ports.Out;

/// <summary>Puerto de salida para guardar y consultar universidades.</summary>
public interface IUniversityRepository
{
    /// <summary>Indica si ya existe una universidad con ese NIT (en cualquier estado).</summary>
    Task<bool> ExistsByNitAsync(string nit, CancellationToken ct);

    /// <summary>Guarda una universidad nueva.</summary>
    /// <exception cref="Nous.Domain.Common.DomainException">
    /// <c>university_nit_already_registered</c> si otro registro guardó el mismo NIT al mismo tiempo.
    /// </exception>
    Task AddAsync(University university, CancellationToken ct);

    /// <summary>
    /// Consulta pública: devuelve la universidad solo si está <see cref="UniversityStatus.Approved"/>;
    /// si está <c>Pending</c> o <c>Rejected</c> se comporta como si no existiera.
    /// </summary>
    Task<University?> GetApprovedByIdAsync(Guid id, CancellationToken ct);
}
