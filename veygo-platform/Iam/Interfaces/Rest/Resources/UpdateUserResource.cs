using System.ComponentModel.DataAnnotations;

namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Changes to the profile of the signed-in user. Fields left out (null) keep their value.
/// </summary>
/// <param name="BirthDate">Birth date <c>yyyy-MM-dd</c>; an empty string removes it.</param>
/// <param name="PhotoUrl">URL (or data URL) of the profile photo.</param>
public record UpdateUserResource(
    [MaxLength(120)] string? FullName,
    [EmailAddress] [MaxLength(254)] string? Email,
    [MaxLength(30)] string? Phone,
    string? BirthDate,
    [MaxLength(200)] string? Address,
    [MaxLength(60)] string? District,
    [MaxLength(500)] string? Bio,
    string? PhotoUrl,
    UserPreferencesResource? Preferences);
