using Veygo.Platform.Shared.Domain.Model.Events;

namespace Veygo.Platform.Reputation.Domain.Model.Events;

/// <summary>
///     Raised when a renter reviews a finished rental. The IAM context uses it to refresh the owner's rating.
/// </summary>
/// <param name="BookingId">The reviewed booking.</param>
/// <param name="VehicleId">The vehicle of the booking.</param>
/// <param name="OwnerId">The reviewed owner.</param>
/// <param name="RenterId">The renter who wrote the review.</param>
/// <param name="Rating">The rating (1 to 5).</param>
public record ReviewCreatedEvent(int BookingId, int VehicleId, int OwnerId, int RenterId, int Rating) : IEvent;
