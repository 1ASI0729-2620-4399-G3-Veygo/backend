namespace Veygo.Platform.Iam.Domain.Model.ValueObjects;

/// <summary>
///     Value object with the driver's license of a renter.
/// </summary>
/// <param name="Number">The license number.</param>
/// <param name="Category">The license category (e.g. <c>A-I</c>).</param>
/// <param name="IssuedAt">The issue date, if known.</param>
/// <param name="ExpiresAt">The expiration date, if known.</param>
/// <param name="Verified">Whether Veygo verified the license.</param>
public record DriverLicense(string Number, string Category, DateOnly? IssuedAt, DateOnly? ExpiresAt, bool Verified)
{
    /// <summary>Default category of a new license.</summary>
    public const string DefaultCategory = "A-I";

    /// <summary>
    ///     Creates an unverified license from its number.
    /// </summary>
    /// <param name="number">The license number.</param>
    /// <returns>The license, or <c>null</c> when the number is empty.</returns>
    public static DriverLicense? FromNumber(string? number) =>
        string.IsNullOrWhiteSpace(number) ? null : new DriverLicense(number.Trim(), DefaultCategory, null, null, false);

    /// <summary>Gets a value indicating whether the license has expired.</summary>
    /// <param name="today">The current business date.</param>
    public bool IsExpired(DateOnly today) => ExpiresAt.HasValue && ExpiresAt.Value < today;
}