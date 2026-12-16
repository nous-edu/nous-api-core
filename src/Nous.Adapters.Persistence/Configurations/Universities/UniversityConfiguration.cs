using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nous.Domain.Universities;

namespace Nous.Adapters.Persistence.Configurations.Universities;

/// <summary>Mapeo de <see cref="University"/> a la tabla <c>core.universities</c>.</summary>
public sealed class UniversityConfiguration : IEntityTypeConfiguration<University>
{
    public const string TableName = "universities";
    public const string NitUniqueIndexName = "ux_universities_nit";
    public const string OwnerUserIdUniqueIndexName = "ux_universities_owner_user_id";
    public const string StatusIndexName = "ix_universities_status";

    private const int EnumMaxLength = 20;

    public void Configure(EntityTypeBuilder<University> builder)
    {
        // El esquema "core" lo pone NousDbContext como esquema por defecto.
        builder.ToTable(TableName);

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.OwnerUserId).IsRequired();
        builder.Property(u => u.Name).IsRequired().HasMaxLength(University.NameMaxLength);
        builder.Property(u => u.Nit).IsRequired().HasMaxLength(University.NitMaxLength);
        builder.Property(u => u.City).IsRequired().HasMaxLength(University.CityMaxLength);
        builder.Property(u => u.Website).HasMaxLength(University.WebsiteMaxLength);
        builder.Property(u => u.LogoUrl).HasMaxLength(University.ImageUrlMaxLength);
        builder.Property(u => u.CoverImageUrl).HasMaxLength(University.ImageUrlMaxLength);
        builder.Property(u => u.Description).HasMaxLength(University.DescriptionMaxLength);
        builder.Property(u => u.HighQualityAccreditation).IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();

        // Los enums se guardan como texto con el valor exacto del contrato (Publica, Pending...).
        builder.Property(u => u.Type).IsRequired().HasConversion<string>().HasMaxLength(EnumMaxLength);
        builder.Property(u => u.Status).IsRequired().HasConversion<string>().HasMaxLength(EnumMaxLength);

        builder.Ignore(u => u.IsPubliclyVisible);

        builder.HasIndex(u => u.Nit).IsUnique().HasDatabaseName(NitUniqueIndexName);
        // Un usuario con rol University administra como máximo una universidad (02-arquitectura.md).
        builder.HasIndex(u => u.OwnerUserId).IsUnique().HasDatabaseName(OwnerUserIdUniqueIndexName);
        // Acelera las consultas públicas (Approved) y el panel admin (?status=Pending).
        builder.HasIndex(u => u.Status).HasDatabaseName(StatusIndexName);

        // Pendiente: la llave foránea OwnerUserId -> core.users se configura cuando exista la entidad User (#6).
    }
}
