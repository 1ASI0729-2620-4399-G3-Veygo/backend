namespace Veygo.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Role a user plays in Veygo.
/// </summary>
/// <remarks>
///     A renter looks for and books vehicles; an owner publishes vehicles and manages their bookings.
///     It is exposed in the REST API in kebab-case (<c>renter</c>, <c>owner</c>).
/// </remarks>
public enum EUserRole
{
    Renter = 0,
    Owner = 1
}