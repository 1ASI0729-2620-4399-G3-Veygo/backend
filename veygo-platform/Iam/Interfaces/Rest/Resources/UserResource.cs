namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     A Veygo user. The password is never returned.
/// </summary>
/// <remarks>
///     When the user is not the signed-in user, private data (document number, birth date, address,
///     license number and last password change) is returned empty.
/// </remarks>
public record UserResource(
    int Id,
    string FullName,
    string Email,
    string Role,
    string Phone,
    string DocumentNumber,
    DriverLicenseResource? DriverLicense,
    string District,
    string OwnerType,
    string PhotoUrl,
    bool IdentityVerified,
    double Rating,
    int ReviewsCount,
    DateTimeOffset? CreatedAt,
    string BirthDate,
    string Address,
    string Bio,
    DateTimeOffset? PasswordUpdatedAt,
    UserPreferencesResource Preferences);
