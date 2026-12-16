using Nous.Domain.Universities;

namespace Nous.Adapters.Persistence.Repositories.Universities;

/// <summary>Filtros reutilizables para consultar universidades.</summary>
public static class UniversityQueryExtensions
{
    /// <summary>
    /// Única regla para cualquier consulta pública (listados, detalle, búsqueda de programas):
    /// solo universidades <see cref="UniversityStatus.Approved"/>. Equivale a <see cref="University.IsPubliclyVisible"/>,
    /// escrita como expresión para que EF Core la traduzca a SQL.
    /// </summary>
    public static IQueryable<University> WherePubliclyVisible(this IQueryable<University> query) =>
        query.Where(u => u.Status == UniversityStatus.Approved);
}
