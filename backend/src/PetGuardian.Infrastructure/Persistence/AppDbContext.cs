using Microsoft.EntityFrameworkCore;
using Npgsql;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Common;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Infrastructure.Persistence;

/// <summary>
/// EF Core's gateway to the PostgreSQL database.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<CaregiverProfile> CaregiverProfiles => Set<CaregiverProfile>();
    public DbSet<CaregiverService> CaregiverServices => Set<CaregiverService>();
    public DbSet<CaregiverAvailability> CaregiverAvailability => Set<CaregiverAvailability>();
    public DbSet<CaregiverTimeOff> CaregiverTimeOff => Set<CaregiverTimeOff>();
    public DbSet<CaregiverDocument> CaregiverDocuments => Set<CaregiverDocument>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingPet> BookingPets => Set<BookingPet>();
    public DbSet<BookingStatusHistory> BookingStatusHistory => Set<BookingStatusHistory>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationParticipant> ConversationParticipants => Set<ConversationParticipant>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<AdminAction> AdminActions => Set<AdminAction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTimestamps();
        try
        {
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
        catch (Exception ex) when (Translate(ex) is { } friendly)
        {
            throw friendly;
        }
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (Exception ex) when (Translate(ex) is { } friendly)
        {
            throw friendly;
        }
    }

    /// <summary>Known database errors become clear 409 responses instead of 500s.</summary>
    private static ConflictException? Translate(Exception ex) => ex switch
    {
        DbUpdateConcurrencyException =>
            new ConflictException("This item was changed by someone else. Please reload and try again."),
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation, ConstraintName: "ex_bookings_no_overlap" } } =>
            new ConflictException("That time slot is already booked. Please choose another time."),
        DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ix_reviews_booking_id_reviewer_id" } } =>
            new ConflictException("You have already reviewed this booking."),
        _ => null
    };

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
