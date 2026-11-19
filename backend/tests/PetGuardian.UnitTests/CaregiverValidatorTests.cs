using FluentValidation.TestHelper;
using PetGuardian.Application.DTOs.Caregivers;
using PetGuardian.Application.Validators;
using PetGuardian.Domain.Enums;

namespace PetGuardian.UnitTests;

public class CaregiverValidatorTests
{
    [Fact]
    public void DuplicateServiceType_IsRejected()
    {
        var request = new SetServicesRequest(
        [
            new ServiceRequest(ServiceType.DogWalking, 300, PriceUnit.PerHour, null),
            new ServiceRequest(ServiceType.DogWalking, 350, PriceUnit.PerHour, null)
        ]);

        new SetServicesRequestValidator().TestValidate(request).ShouldHaveValidationErrorFor(x => x.Services);
    }

    [Fact]
    public void FreeService_IsRejected()
    {
        var request = new SetServicesRequest([new ServiceRequest(ServiceType.Grooming, 0, PriceUnit.PerVisit, null)]);
        Assert.False(new SetServicesRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void ValidSchedule_Passes()
    {
        var request = new SetAvailabilityRequest(
        [
            new AvailabilitySlotDto(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(12, 0)),
            new AvailabilitySlotDto(DayOfWeek.Monday, new TimeOnly(14, 0), new TimeOnly(18, 0))
        ]);

        new SetAvailabilityRequestValidator().TestValidate(request).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void OverlappingSlots_AreRejected()
    {
        var request = new SetAvailabilityRequest(
        [
            new AvailabilitySlotDto(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(13, 0)),
            new AvailabilitySlotDto(DayOfWeek.Monday, new TimeOnly(12, 0), new TimeOnly(18, 0))
        ]);

        new SetAvailabilityRequestValidator().TestValidate(request).ShouldHaveValidationErrorFor(x => x.Slots);
    }

    [Fact]
    public void EndBeforeStart_IsRejected()
    {
        var request = new SetAvailabilityRequest(
            [new AvailabilitySlotDto(DayOfWeek.Friday, new TimeOnly(18, 0), new TimeOnly(9, 0))]);

        Assert.False(new SetAvailabilityRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void MaxPriceBelowMinPrice_IsRejected()
    {
        var query = new CaregiverSearchQuery { MinPrice = 500, MaxPrice = 100 };
        new CaregiverSearchQueryValidator().TestValidate(query).ShouldHaveValidationErrorFor(x => x.MaxPrice);
    }
}
