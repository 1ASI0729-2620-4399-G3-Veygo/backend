using Veygo.Platform.Iam.Domain.Model.ValueObjects;

namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to partially update the profile of a user. Null values keep the current data.
/// </summary>
public record UpdateUserProfileCommand(
    int UserId,
    string? FullName,
    string? Email,
    string? Phone,
    DateOnly? BirthDate,
    bool ClearBirthDate,
    string? Address,
    string? District,
    string? Bio,
    string? PhotoUrl,
    UserPreferences? Preferences);