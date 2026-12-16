using Nous.Domain.Common;
using Nous.Domain.Universities;

namespace Nous.Domain.Tests.Universities;

public class UniversityTests
{
    private static readonly Guid OwnerUserId = Guid.Parse("6f1c2d3e-0000-4000-8000-000000000009");
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);

    private static University RegisterValid(
        Guid? ownerUserId = null,
        string name = "Instituto Nuevo",
        string nit = "900000000-9",
        UniversityType type = UniversityType.Privada,
        string city = "Cali",
        string? website = "https://instituto.edu.co",
        string? description = "Institución con programas técnicos y profesionales.",
        DateTimeOffset? createdAt = null) =>
        University.Register(
            ownerUserId ?? OwnerUserId,
            name,
            nit,
            type,
            city,
            website,
            description,
            createdAt ?? CreatedAt);

    [Fact]
    public void Registrar_deja_la_universidad_pendiente_y_sin_acreditacion()
    {
        var university = RegisterValid();

        Assert.Equal(UniversityStatus.Pending, university.Status);
        Assert.False(university.HighQualityAccreditation);
        Assert.NotEqual(Guid.Empty, university.Id);
    }

    [Fact]
    public void Una_universidad_pendiente_no_es_visible_al_publico()
    {
        var university = RegisterValid();

        Assert.False(university.IsPubliclyVisible);
    }

    [Fact]
    public void Registrar_guarda_los_datos_recibidos()
    {
        var university = RegisterValid();

        Assert.Equal(OwnerUserId, university.OwnerUserId);
        Assert.Equal("Instituto Nuevo", university.Name);
        Assert.Equal("900000000-9", university.Nit);
        Assert.Equal(UniversityType.Privada, university.Type);
        Assert.Equal("Cali", university.City);
        Assert.Equal("https://instituto.edu.co", university.Website);
        Assert.Equal("Institución con programas técnicos y profesionales.", university.Description);
        Assert.Equal(CreatedAt, university.CreatedAt);
        Assert.Null(university.LogoUrl);
        Assert.Null(university.CoverImageUrl);
    }

    [Fact]
    public void Registrar_quita_espacios_sobrantes_de_los_textos()
    {
        var university = RegisterValid(
            name: "  Instituto Nuevo  ",
            city: "  Cali ",
            website: " https://instituto.edu.co ",
            description: "  Descripción  ");

        Assert.Equal("Instituto Nuevo", university.Name);
        Assert.Equal("Cali", university.City);
        Assert.Equal("https://instituto.edu.co", university.Website);
        Assert.Equal("Descripción", university.Description);
    }

    [Fact]
    public void Registrar_convierte_la_fecha_a_utc()
    {
        var bogota = new DateTimeOffset(2026, 12, 13, 5, 0, 0, TimeSpan.FromHours(-5));

        var university = RegisterValid(createdAt: bogota);

        Assert.Equal(TimeSpan.Zero, university.CreatedAt.Offset);
        Assert.Equal(CreatedAt, university.CreatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Sitio_web_y_descripcion_vacios_quedan_nulos(string? empty)
    {
        var university = RegisterValid(website: empty, description: empty);

        Assert.Null(university.Website);
        Assert.Null(university.Description);
    }

    [Theory]
    [InlineData("890.101.681-9", "890101681-9")]
    [InlineData(" 890 101 681-9 ", "890101681-9")]
    [InlineData("8901016819", "8901016819")]
    public void Registrar_normaliza_el_nit(string nit, string expected)
    {
        var university = RegisterValid(nit: nit);

        Assert.Equal(expected, university.Nit);
    }

    [Theory]
    [InlineData("890.101.681-9", "890101681-9")]
    [InlineData(null, "")]
    [InlineData("   ", "")]
    public void NormalizeNit_quita_puntos_y_espacios(string? nit, string expected)
    {
        Assert.Equal(expected, University.NormalizeNit(nit));
    }

    [Fact]
    public void Rechaza_un_responsable_vacio()
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(ownerUserId: Guid.Empty));

        Assert.Equal("university_owner_required", ex.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("UN")]
    public void Rechaza_un_nombre_vacio_o_muy_corto(string name)
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(name: name));

        Assert.Equal("university_name_invalid", ex.Code);
    }

    [Fact]
    public void Rechaza_un_nombre_muy_largo()
    {
        var ex = Assert.Throws<DomainException>(() =>
            RegisterValid(name: new string('a', University.NameMaxLength + 1)));

        Assert.Equal("university_name_invalid", ex.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("123456")]
    [InlineData("1234567890123")]
    [InlineData("900000000-")]
    [InlineData("900000000-12")]
    [InlineData("90000A000-9")]
    public void Rechaza_un_nit_con_formato_invalido(string nit)
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(nit: nit));

        Assert.Equal("university_nit_invalid", ex.Code);
    }

    [Fact]
    public void Rechaza_un_tipo_que_no_existe()
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(type: (UniversityType)99));

        Assert.Equal("university_type_invalid", ex.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rechaza_una_ciudad_vacia(string city)
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(city: city));

        Assert.Equal("university_city_required", ex.Code);
    }

    [Fact]
    public void Rechaza_una_ciudad_muy_larga()
    {
        var ex = Assert.Throws<DomainException>(() =>
            RegisterValid(city: new string('a', University.CityMaxLength + 1)));

        Assert.Equal("university_city_invalid", ex.Code);
    }

    [Theory]
    [InlineData("instituto.edu.co")]
    [InlineData("ftp://instituto.edu.co")]
    [InlineData("javascript:alert(1)")]
    [InlineData("no es una url")]
    public void Rechaza_un_sitio_web_que_no_es_http(string website)
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(website: website));

        Assert.Equal("university_website_invalid", ex.Code);
    }

    [Fact]
    public void Acepta_un_sitio_web_http()
    {
        var university = RegisterValid(website: "http://instituto.edu.co");

        Assert.Equal("http://instituto.edu.co", university.Website);
    }

    [Fact]
    public void Rechaza_una_descripcion_muy_larga()
    {
        var ex = Assert.Throws<DomainException>(() =>
            RegisterValid(description: new string('a', University.DescriptionMaxLength + 1)));

        Assert.Equal("university_description_too_long", ex.Code);
    }

    [Fact]
    public void Acepta_una_descripcion_del_largo_maximo()
    {
        var description = new string('a', University.DescriptionMaxLength);

        var university = RegisterValid(description: description);

        Assert.Equal(description, university.Description);
    }

    [Fact]
    public void Rechaza_una_fecha_de_registro_vacia()
    {
        var ex = Assert.Throws<DomainException>(() => RegisterValid(createdAt: default(DateTimeOffset)));

        Assert.Equal("university_created_at_required", ex.Code);
    }
}
