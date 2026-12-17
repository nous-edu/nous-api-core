using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nous.Domain.Catalog;

namespace Nous.Adapters.Persistence.Configurations.Catalog;

public class CareerConfiguration : IEntityTypeConfiguration<Career>
{
    public void Configure(EntityTypeBuilder<Career> builder)
    {
        builder.ToTable("careers");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(160).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
        builder.Property(c => c.KnowledgeArea).HasMaxLength(80).IsRequired();
        builder.HasIndex(c => c.KnowledgeArea);
        builder.Property(c => c.RiasecCodes).HasMaxLength(3).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.GraduateProfile).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.JobField).HasMaxLength(2000).IsRequired();
    }
}
