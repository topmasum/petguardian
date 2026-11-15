using Microsoft.EntityFrameworkCore;

namespace PetGuardian.Infrastructure.Persistence;

/// <summary>
/// EF Core's gateway to the PostgreSQL database.
/// DbSets (tables) are added in Phase 1.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> class in this project (Phase 1).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}