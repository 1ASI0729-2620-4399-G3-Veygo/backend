using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Interfaces.Rest.Resources;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;

namespace Veygo.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembles a <see cref="UserResource" /> from a <see cref="User" />.
/// </summary>
public static class UserResourceFromEntityAssembler
{
    /// <summary>
    ///     Builds the resource of a user.
    /// </summary>
    /// <param name="entity">The user.</param>
    /// <param name="includePrivateData">True for the signed-in user; false hides the private data.</param>
    public static UserResource ToResourceFromEntity(User entity, bool includePrivateData = true)
    {
        var license = entity.DriverLicense;
        return new UserResource(
            entity.Id,
            entity.FullName,
            entity.Email,
            EnumValueAssembler.ToValue(entity.Role),
            entity.Phone,
            includePrivateData ? entity.DocumentNumber : string.Empty,
            license is null
                ? null
                : new DriverLicenseResource(includePrivateData ? license.Number : Mask(license.Number), license.Category,
                    includePrivateData ? DateValueAssembler.ToValue(license.IssuedAt) : string.Empty,
                    DateValueAssembler.ToValue(license.ExpiresAt), license.Verified),
            entity.District,
            EnumValueAssembler.ToValue(entity.OwnerType),
            entity.PhotoUrl,
            entity.IdentityVerified,
            entity.Rating,
            entity.ReviewsCount,
            entity.CreatedAt,
            includePrivateData ? DateValueAssembler.ToValue(entity.BirthDate) : string.Empty,
            includePrivateData ? entity.Address : string.Empty,
            entity.Bio,
            includePrivateData ? entity.PasswordUpdatedAt : null,
            new UserPreferencesResource(entity.Preferences.Notifications, entity.Preferences.Promotions,
                entity.Preferences.TwoFactor, entity.Preferences.DarkMode));
    }

    /// <summary>
    ///     Hides all but the last 3 characters of a value (e.g. <c>******678</c>).
    /// </summary>
    private static string Mask(string value) =>
        value.Length <= 3 ? new string('*', value.Length) : new string('*', value.Length - 3) + value[^3..];

    /// <summary>
    ///     Builds the resource returned when signing in.
    /// </summary>
    public static AuthenticatedUserResource ToAuthenticatedResource(User entity, string token) =>
        new(ToResourceFromEntity(entity), token);
}
