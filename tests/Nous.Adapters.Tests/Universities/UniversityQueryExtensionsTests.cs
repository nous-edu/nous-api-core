using Microsoft.EntityFrameworkCore;
using Nous.Adapters.Persistence.Repositories.Universities;
using Nous.Domain.Universities;

namespace Nous.Adapters.Tests.Universities;

public class UniversityQueryExtensionsTests
{
    private static University PendingUniversity(string nit) =>
        University.Register(
            Guid.NewGuid(),
            "Instituto Nuevo",
            nit,
            UniversityType.Privada,
            "Cali",
            website: null,
            description: null,
            new DateTimeOffset(2026, 12, 13, 10, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Una_universidad_pendiente_no_aparece_en_consultas_publicas()
    {
        var universities = new[] { PendingUniversity("900000000-9"), PendingUniversity("900000001-7") };

        var visible = universities.AsQueryable().WherePubliclyVisible().ToList();

        Assert.Empty(visible);
    }

    [Fact]
    public void En_sql_filtra_por_estado_Approved()
    {
        using var db = ModelOnlyDbContext.Create();

        var sql = db.Set<University>().WherePubliclyVisible().ToQueryString();

        Assert.Contains("\"Status\" = 'Approved'", sql);
    }
}
