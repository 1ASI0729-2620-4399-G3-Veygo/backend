namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Driver's license of a renter. Dates use the format <c>yyyy-MM-dd</c> (empty when unknown).
/// </summary>
public record DriverLicenseResource(string Number, string Category, string IssuedAt, string ExpiresAt, bool Verified);
