using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Interfaces;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.API.BackgroundJobs;

/// <summary>
/// Every 5 minutes: pending requests whose start time has passed become Expired,
/// which frees the time slot, and the owner is notified.
/// Disable with configuration "Bookings:ExpiryJobEnabled" = false (tests do this).
/// </summary>
public sealed class BookingExpiryJob(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<BookingExpiryJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Bookings:ExpiryJobEnabled", true))
        {
            return;
        }

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            try
            {
                await ExpireOverdueAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Booking expiry job failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ExpireOverdueAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var now = DateTimeOffset.UtcNow;

        var overdue = await db.Bookings
            .Where(b => b.Status == BookingStatus.Pending && b.StartsAt <= now)
            .OrderBy(b => b.StartsAt)
            .Take(100)
            .ToListAsync(ct);

        if (overdue.Count == 0) return;

        foreach (var booking in overdue)
        {
            booking.Status = BookingStatus.Expired;
            db.BookingStatusHistory.Add(new BookingStatusHistory
            {
                BookingId = booking.Id,
                FromStatus = BookingStatus.Pending,
                ToStatus = BookingStatus.Expired,
                Reason = "The caregiver did not respond before the start time."
            });
            db.Notifications.Add(new Notification
            {
                RecipientId = booking.OwnerId,
                Type = NotificationType.BookingExpired,
                Title = "Booking request expired",
                Body = "Your booking request expired because the caregiver did not respond in time.",
                BookingId = booking.Id
            });
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Expired {Count} unanswered booking requests.", overdue.Count);
    }
}
