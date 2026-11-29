namespace Veygo.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Value object with the preferences a user sets in the profile.
/// </summary>
/// <param name="Notifications">Receive booking and message notifications.</param>
/// <param name="Promotions">Receive promotions.</param>
/// <param name="TwoFactor">Two-factor authentication enabled.</param>
/// <param name="DarkMode">Dark theme enabled.</param>
public record UserPreferences(bool Notifications, bool Promotions, bool TwoFactor, bool DarkMode)
{
    /// <summary>Preferences of a new account.</summary>
    public static UserPreferences Default => new(true, true, false, false);
}