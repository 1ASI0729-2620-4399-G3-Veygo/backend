using Veygo.Platform.Iam.Domain.Model.ValueObjects;

namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to create a new Veygo account.
/// </summary>
public record SignUpCommand(
    string FullName,
    string Email,
    string Password,
    EUserRole Role,
    string? Phone,
    string? DocumentNumber,
    string? DriverLicenseNumber,
    string? District,
    EOwnerType? OwnerType);
    