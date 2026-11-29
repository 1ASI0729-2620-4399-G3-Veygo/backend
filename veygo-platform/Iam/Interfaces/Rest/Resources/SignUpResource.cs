using System.ComponentModel.DataAnnotations;

namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Data to create a Veygo account.
/// </summary>
/// <param name="FullName">Full name.</param>
/// <param name="Email">Email used to sign in.</param>
/// <param name="Password">Password (at least 8 characters).</param>
/// <param name="Role"><c>renter</c> or <c>owner</c>.</param>
/// <param name="Phone">Contact phone.</param>
/// <param name="DocumentNumber">National identity document (DNI).</param>
/// <param name="DriverLicenseNumber">Driver's license number (renters).</param>
/// <param name="District">District of residence.</param>
/// <param name="OwnerType"><c>individual</c> or <c>small-agency</c> (owners).</param>
public record SignUpResource(
    [Required] [MaxLength(120)] string FullName,
    [Required] [EmailAddress] [MaxLength(254)] string Email,
    [Required] [MinLength(8)] string Password,
    [Required] string Role,
    [MaxLength(30)] string? Phone,
    [MaxLength(20)] string? DocumentNumber,
    [MaxLength(20)] string? DriverLicenseNumber,
    [MaxLength(60)] string? District,
    string? OwnerType);
