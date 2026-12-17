using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nous.Adapters.Persistence.Users;

namespace Nous.Adapters.Persistence;

public class NousDbContext(DbContextOptions<NousDbContext> options)
    : IdentityDbContext<IdentityAccount, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("core");
        // Cada módulo agrega sus tablas con un IEntityTypeConfiguration en Configurations/<Módulo>/
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NousDbContext).Assembly);
    }
}
