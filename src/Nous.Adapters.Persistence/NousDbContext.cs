using Microsoft.EntityFrameworkCore;

namespace Nous.Adapters.Persistence;

public class NousDbContext(DbContextOptions<NousDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("core");
        // Cada módulo agrega sus tablas con un IEntityTypeConfiguration en Configurations/<Módulo>/
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NousDbContext).Assembly);
    }
}
