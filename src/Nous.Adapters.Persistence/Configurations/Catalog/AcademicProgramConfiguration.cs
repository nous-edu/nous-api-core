using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Nous.Adapters.Persistence.Configurations.Catalog;

public interface IAcademicProgramConfiguration : IEntityTypeConfiguration<AcademicProgram>
{
    public void Configure(EntityTypeBuilder<AcademicProgram> builder)
    {
        builder.ToTable("programs");
        builder.HasKey(program => program.Id);

        builder.Property(program => program.Name).IsRequired();
        builder.Property(program => program.Description).IsRequired(false);
        builder.Property(program => program.Level).IsRequired();
        builder.Property(program => program.Modality).IsRequired();
        builder.Property(program => program.DurationSemesters).IsRequired(false);
        builder.Property(program => program.TuitionCop).IsRequired(false);
        builder.Property(program => program.UniversityId).IsRequired();
    }
}
