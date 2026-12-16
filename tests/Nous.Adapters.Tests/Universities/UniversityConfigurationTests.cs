using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Nous.Adapters.Persistence;
using Nous.Adapters.Persistence.Configurations.Universities;
using Nous.Domain.Universities;

namespace Nous.Adapters.Tests.Universities;

/// <summary>Verifica el mapeo de University sin abrir conexión a PostgreSQL.</summary>
public class UniversityConfigurationTests
{
    private static IEntityType UniversityEntity()
    {
        using var db = ModelOnlyDbContext.Create();
        return db.Model.FindEntityType(typeof(University))
               ?? throw new InvalidOperationException("University no está mapeada en NousDbContext.");
    }

    [Fact]
    public void Se_guarda_en_la_tabla_universities_del_esquema_core()
    {
        var entity = UniversityEntity();

        Assert.Equal("universities", entity.GetTableName());
        Assert.Equal("core", entity.GetSchema());
    }

    [Fact]
    public void El_nit_es_unico()
    {
        var index = FindIndex(UniversityConfiguration.NitUniqueIndexName);

        Assert.True(index.IsUnique);
        Assert.Equal([nameof(University.Nit)], index.Properties.Select(p => p.Name));
    }

    [Fact]
    public void Un_usuario_administra_como_maximo_una_universidad()
    {
        var index = FindIndex(UniversityConfiguration.OwnerUserIdUniqueIndexName);

        Assert.True(index.IsUnique);
        Assert.Equal([nameof(University.OwnerUserId)], index.Properties.Select(p => p.Name));
    }

    [Fact]
    public void El_estado_tiene_indice_para_las_consultas_publicas()
    {
        var index = FindIndex(UniversityConfiguration.StatusIndexName);

        Assert.False(index.IsUnique);
        Assert.Equal([nameof(University.Status)], index.Properties.Select(p => p.Name));
    }

    [Theory]
    [InlineData(nameof(University.Status))]
    [InlineData(nameof(University.Type))]
    public void Los_enums_se_guardan_como_texto(string propertyName)
    {
        var property = UniversityEntity().FindProperty(propertyName)!;

        Assert.Equal(typeof(string), property.GetProviderClrType());
        Assert.False(property.IsNullable);
    }

    [Theory]
    [InlineData(nameof(University.Name), University.NameMaxLength, false)]
    [InlineData(nameof(University.Nit), University.NitMaxLength, false)]
    [InlineData(nameof(University.City), University.CityMaxLength, false)]
    [InlineData(nameof(University.Website), University.WebsiteMaxLength, true)]
    [InlineData(nameof(University.LogoUrl), University.ImageUrlMaxLength, true)]
    [InlineData(nameof(University.CoverImageUrl), University.ImageUrlMaxLength, true)]
    [InlineData(nameof(University.Description), University.DescriptionMaxLength, true)]
    public void Los_textos_respetan_los_limites_del_dominio(string propertyName, int maxLength, bool nullable)
    {
        var property = UniversityEntity().FindProperty(propertyName)!;

        Assert.Equal(maxLength, property.GetMaxLength());
        Assert.Equal(nullable, property.IsNullable);
    }

    [Fact]
    public void El_id_lo_genera_el_dominio_y_no_la_base()
    {
        var property = UniversityEntity().FindProperty(nameof(University.Id))!;

        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IsPubliclyVisible_no_es_una_columna()
    {
        Assert.Null(UniversityEntity().FindProperty(nameof(University.IsPubliclyVisible)));
    }

    private static IIndex FindIndex(string databaseName) =>
        UniversityEntity().GetIndexes().Single(i => i.GetDatabaseName() == databaseName);
}

/// <summary>Contexto con el proveedor de PostgreSQL que solo construye el modelo: nunca abre conexión.</summary>
internal static class ModelOnlyDbContext
{
    public static NousDbContext Create() =>
        new(new DbContextOptionsBuilder<NousDbContext>()
            .UseNpgsql("Host=localhost;Database=nous_model_only")
            .Options);
}
