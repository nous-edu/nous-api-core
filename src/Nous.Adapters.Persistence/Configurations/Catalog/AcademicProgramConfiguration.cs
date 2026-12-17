using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nous.Domain.Catalog;

namespace Nous.Adapters.Persistence.Configurations.Catalog;

public class AcademicProgramConfiguration : IEntityTypeConfiguration<AcademicProgram>
{
    public void Configure(EntityTypeBuilder<AcademicProgram> builder)
    {
        builder.ToTable("programs");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        // La FK a Universities la agrega CS-3 cuando exista la entidad University
        builder.Property(p => p.UniversityId).IsRequired();
        builder.HasIndex(p => p.UniversityId);

        builder.HasOne<Career>()
            .WithMany()
            .HasForeignKey(p => p.CareerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.Title).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Level).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.Modality).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.Schedule).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(p => p.City).HasMaxLength(100).IsRequired();
        builder.Property(p => p.DurationSemesters).IsRequired();

        // Pesos colombianos enteros: numeric(12,0)
        builder.Property(p => p.CostPerSemester)
            .HasConversion(m => m!.Amount, v => new Money(v))
            .HasPrecision(12, 0);

        builder.Property(p => p.SniesCode).HasMaxLength(20);
        builder.Property(p => p.AdmissionRequirements).HasMaxLength(2000);
        builder.Property(p => p.CurriculumUrl).HasMaxLength(500);
        builder.Property(p => p.IsPublished).IsRequired();

        // Filtros más usados en la búsqueda pública
        builder.HasIndex(p => new { p.IsPublished, p.City });
    }
}
