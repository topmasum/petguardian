using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PetGuardian.Application.Common.Exceptions;
using PetGuardian.Application.DTOs.Reports;
using PetGuardian.Application.Interfaces;
using PetGuardian.Application.Mappings;
using PetGuardian.Domain.Entities;
using PetGuardian.Domain.Enums;

namespace PetGuardian.Application.Services;

public sealed class ReportService(
    IAppDbContext db,
    ICurrentUser currentUser,
    IValidator<CreateReportRequest> validator) : IReportService
{
    public async Task<ReportDto> CreateAsync(CreateReportRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var me = currentUser.UserId;
        var id = request.TargetId;

        // The target must exist AND be something I can actually see. Otherwise 404, so
        // nobody can use reports to probe for ids.
        var report = new Report { ReporterId = me, Reason = request.Reason!.Trim(), Description = Clean(request.Description) };
        switch (request.TargetType)
        {
            case ReportTargetType.Profile:
                if (id == me) throw new BusinessRuleException("You cannot report yourself.");
                if (!await db.Profiles.AnyAsync(p => p.Id == id && p.Role != null, ct)) throw new NotFoundException("User not found.");
                report.ReportedProfileId = id;
                break;

            case ReportTargetType.Review:
                if (!await db.Reviews.AnyAsync(r => r.Id == id && !r.IsHidden && r.ReviewerId != me, ct)) throw new NotFoundException("Review not found.");
                report.ReportedReviewId = id;
                break;

            case ReportTargetType.Booking:
                if (!await db.Bookings.AnyAsync(b => b.Id == id && (b.OwnerId == me || b.CaregiverId == me), ct)) throw new NotFoundException("Booking not found.");
                report.ReportedBookingId = id;
                break;

            case ReportTargetType.Message:
                var visible = await db.Messages.AnyAsync(m => m.Id == id && m.SenderId != me
                    && m.Conversation.Participants.Any(p => p.ProfileId == me), ct);
                if (!visible) throw new NotFoundException("Message not found.");
                report.ReportedMessageId = id;
                break;
        }

        // One open report per person per target is enough.
        var duplicate = await db.Reports.AnyAsync(r => r.ReporterId == me
            && (r.Status == ReportStatus.Open || r.Status == ReportStatus.UnderReview)
            && r.ReportedProfileId == report.ReportedProfileId
            && r.ReportedReviewId == report.ReportedReviewId
            && r.ReportedBookingId == report.ReportedBookingId
            && r.ReportedMessageId == report.ReportedMessageId, ct);
        if (duplicate) throw new ConflictException("You have already reported this. An admin will look at it.");

        db.Reports.Add(report);
        await db.SaveChangesAsync(ct);

        var myName = await db.Profiles.Where(p => p.Id == me).Select(p => p.FullName).FirstAsync(ct);
        return report.ToDto(myName);
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
