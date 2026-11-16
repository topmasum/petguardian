using Microsoft.EntityFrameworkCore;
using PetGuardian.Domain.Common;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence;

/// <summary>
/// EF Core's gateway to the PostgreSQL database.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<CaregiverProfile> CaregiverProfiles => Set<CaregiverProfile>();
    public DbSet<CaregiverService> CaregiverServices => Set<CaregiverService>();
    public DbSet<CaregiverAvailability> CaregiverAvailability => Set<CaregiverAvailability>();
    public DbSet<CaregiverTimeOff> CaregiverTimeOff => Set<CaregiverTimeOff>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingPet> BookingPets => Set<BookingPet>();
    public DbSet<BookingStatusHistory> BookingStatusHistory => Set<BookingStatusHistory>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>Fills CreatedAt / UpdatedAt automatically.</summary>
    private void ApplyTimestamps()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Property(e => e.CreatedAt).IsModified = false;
            }
        }
    }
}
