using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Nous.Adapters.Persistence.Configurations.Catalog;

public sealed class ICatalogConfiguration : IEntityTypeConfiguration<Career>
{
    public void Configure(EntityTypeBuilder<Career> builder)
    {
        builder.ToTable("careers");
        builder.HasKey(career => career.Id);

        builder.Property(career => career.name).IsRequired();
        builder.Property(career => career.slug).IsRequired();
        builder.Property(career => career.knowledgeArea).IsRequired();
        builder.Property(career => career.riasecCodes).IsRequired();
        builder.Property(career => career.description).IsRequired();
        builder.Property(career => career.graduateProfile).IsRequired();
        builder.Property(career => career.jobField).IsRequired();
    }
}


