namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Preferences of a user.
/// </summary>
public record UserPreferencesResource(bool Notifications, bool Promotions, bool TwoFactor, bool DarkMode);
