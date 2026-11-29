using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Iam.Domain.Model.ValueObjects;
using Veygo.Platform.Iam.Interfaces.Rest.Resources;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;

namespace Veygo.Platform.Iam.Interfaces.Rest.Transform;

/// <summary>
///     Assembles the IAM commands from the REST resources.
/// </summary>
public static class UserCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource) =>
        new(resource.FullName, resource.Email, resource.Password,
            EnumValueAssembler.ToEnum<EUserRole>(resource.Role, "role"), resource.Phone, resource.DocumentNumber,
            resource.DriverLicenseNumber, resource.District,
            EnumValueAssembler.ToOptionalEnum<EOwnerType>(resource.OwnerType, "ownerType"));

    public static SignInCommand ToCommandFromResource(SignInResource resource) =>
        new(resource.Email, resource.Password);

    public static UpdateUserProfileCommand ToCommandFromResource(int userId, UpdateUserResource resource) =>
        new(userId, resource.FullName, resource.Email, resource.Phone,
            DateValueAssembler.ToOptionalDate(resource.BirthDate, "birthDate"),
            resource.BirthDate is not null && string.IsNullOrWhiteSpace(resource.BirthDate),
            resource.Address, resource.District, resource.Bio, resource.PhotoUrl,
            resource.Preferences is null
                ? null
                : new UserPreferences(resource.Preferences.Notifications, resource.Preferences.Promotions,
                    resource.Preferences.TwoFactor, resource.Preferences.DarkMode));

    public static ChangePasswordCommand ToCommandFromResource(int userId, ChangePasswordResource resource) =>
        new(userId, resource.CurrentPassword, resource.NewPassword);
}
