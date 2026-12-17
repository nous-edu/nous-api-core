using Nous.Domain.Catalog;
using Nous.Domain.Common;

namespace Nous.Domain.Tests.Catalog;

public class CareerTests
{
    private static Career Create(string slug = "ingenieria-de-sistemas", string riasec = "IR", string name = "Ingeniería de Sistemas") =>
        new(name, slug, "Ingeniería", riasec, "Descripción", "Perfil", "Campo laboral");

    [Fact]
    public void Crea_una_carrera_valida()
    {
        var career = Create(riasec: "ir");

        Assert.NotEqual(Guid.Empty, career.Id);
        Assert.Equal("ingenieria-de-sistemas", career.Slug);
        Assert.Equal("IR", career.RiasecCodes);
    }

    [Theory]
    [InlineData("Ingenieria")]
    [InlineData("ingeniería-de-sistemas")]
    [InlineData("ingenieria de sistemas")]
    [InlineData("-sistemas")]
    [InlineData("")]
    public void Rechaza_slugs_invalidos(string slug)
    {
        var ex = Assert.Throws<DomainException>(() => Create(slug: slug));
        Assert.Equal("career_slug_invalid", ex.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("XZ")]
    [InlineData("RIAS")]
    public void Rechaza_codigos_riasec_invalidos(string riasec)
    {
        var ex = Assert.Throws<DomainException>(() => Create(riasec: riasec));
        Assert.Equal("career_riasec_invalid", ex.Code);
    }

    [Fact]
    public void Exige_nombre()
    {
        var ex = Assert.Throws<DomainException>(() => Create(name: "  "));
        Assert.Equal("career_name_required", ex.Code);
    }
}
