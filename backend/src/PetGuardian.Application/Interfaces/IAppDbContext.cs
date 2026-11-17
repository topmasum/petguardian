using Microsoft.EntityFrameworkCore;
using PetGuardian.Domain.Entities;

namespace PetGuardian.Application.Interfaces;

/// <summary>
/// The database as seen by Application services. Implemented by AppDbContext
/// in Infrastructure, so services never depend on PostgreSQL directly.
/// </summary>
public interface IAppDbContext
{
    DbSet<Profile> Profiles { get; }
    DbSet<Pet> Pets { get; }
    DbSet<CaregiverProfile> CaregiverProfiles { get; }
    DbSet<CaregiverService> CaregiverServices { get; }
    DbSet<CaregiverAvailability> CaregiverAvailability { get; }
    DbSet<CaregiverTimeOff> CaregiverTimeOff { get; }
    DbSet<CaregiverDocument> CaregiverDocuments { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<BookingPet> BookingPets { get; }
    DbSet<BookingStatusHistory> BookingStatusHistory { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Conversation> Conversations { get; }
    DbSet<ConversationParticipant> ConversationParticipants { get; }
    DbSet<Message> Messages { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<Report> Reports { get; }
    DbSet<AdminAction> AdminActions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
