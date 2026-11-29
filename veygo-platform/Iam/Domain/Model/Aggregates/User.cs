using System.Net.Mail;
using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Iam.Domain.Model.ValueObjects;
using Veygo.Platform.Shared.Domain.Model.Aggregates.Internal;
using Veygo.Platform.Shared.Domain.Model.Entities;

namespace Veygo.Platform.Iam.Domain.Model.Aggregates;

/// <summary>
///     User aggregate root: a Veygo account (renter or owner) and its credentials.
/// </summary>
/// <remarks>
///     The password is never stored: the aggregate only keeps its BCrypt hash, produced by the hashing service of
///     the application layer.
/// </remarks>
public class User : AggregateRoot, IAuditableEntity
{
    /// <summary>Minimum length of a password.</summary>
    public const int MinPasswordLength = 8;

    /// <summary>Maximum length of the full name.</summary>
    public const int MaxFullNameLength = 120;

    /// <summary>Maximum length of the email.</summary>
    public const int MaxEmailLength = 254;

    /// <summary>Maximum length of the presentation shown in the public profile.</summary>
    public const int MaxBioLength = 500;

    /// <summary>
    ///     Default constructor required by EF Core.
    /// </summary>
    protected User()
    {
        FullName = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        Phone = string.Empty;
        DocumentNumber = string.Empty;
        District = string.Empty;
        PhotoUrl = string.Empty;
        Address = string.Empty;
        Bio = string.Empty;
        Preferences = UserPreferences.Default;
    }

    /// <summary>
    ///     Creates a new account.
    /// </summary>
    /// <param name="command">The sign-up data.</param>
    /// <param name="passwordHash">The hash of the password.</param>
    /// <exception cref="ArgumentException">When a domain invariant is violated.</exception>
    public User(SignUpCommand command, string passwordHash) : this()
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        FullName = NormalizeFullName(command.FullName);
        Email = NormalizeEmail(command.Email);
        Role = command.Role;
        Phone = command.Phone?.Trim() ?? string.Empty;
        DocumentNumber = command.DocumentNumber?.Trim() ?? string.Empty;
        District = command.District?.Trim() ?? string.Empty;
        OwnerType = command.Role == EUserRole.Owner ? command.OwnerType ?? EOwnerType.Individual : null;
        DriverLicense = command.Role == EUserRole.Renter ? DriverLicense.FromNumber(command.DriverLicenseNumber) : null;
        PasswordHash = passwordHash;
        PasswordUpdatedAt = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public EUserRole Role { get; private set; }
    public string Phone { get; private set; }
    public string DocumentNumber { get; private set; }
    public DriverLicense? DriverLicense { get; private set; }
    public string District { get; private set; }
    public EOwnerType? OwnerType { get; private set; }
    public string PhotoUrl { get; private set; }
    public bool IdentityVerified { get; private set; }
    public double Rating { get; private set; }
    public int ReviewsCount { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public string Address { get; private set; }
    public string Bio { get; private set; }
    public DateTimeOffset? PasswordUpdatedAt { get; private set; }
    public UserPreferences Preferences { get; private set; }

    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Gets a value indicating whether the user publishes vehicles.</summary>
    public bool IsOwner => Role == EUserRole.Owner;

    /// <summary>Gets a value indicating whether the user rents vehicles.</summary>
    public bool IsRenter => Role == EUserRole.Renter;

    /// <summary>
    ///     Updates the profile data. Null values keep the current data.
    /// </summary>
    /// <param name="command">The changes.</param>
    /// <exception cref="ArgumentException">When a domain invariant is violated.</exception>
    public void UpdateProfile(UpdateUserProfileCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (command.FullName is not null) FullName = NormalizeFullName(command.FullName);
        if (command.Email is not null) Email = NormalizeEmail(command.Email);
        if (command.Phone is not null) Phone = command.Phone.Trim();
        if (command.ClearBirthDate) BirthDate = null;
        else if (command.BirthDate.HasValue) BirthDate = command.BirthDate;
        if (command.Address is not null) Address = command.Address.Trim();
        if (command.District is not null) District = command.District.Trim();
        if (command.Bio is not null)
        {
            var bio = command.Bio.Trim();
            if (bio.Length > MaxBioLength)
                throw new ArgumentException($"The bio must have at most {MaxBioLength} characters.", nameof(command));
            Bio = bio;
        }

        if (command.PhotoUrl is not null) PhotoUrl = command.PhotoUrl.Trim();
        if (command.Preferences is not null) Preferences = command.Preferences;
    }

    /// <summary>
    ///     Replaces the password hash.
    /// </summary>
    /// <param name="passwordHash">The hash of the new password.</param>
    public void ChangePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        PasswordHash = passwordHash;
        PasswordUpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    ///     Updates the reputation summary computed from the reviews the user received.
    /// </summary>
    /// <param name="rating">The average rating (0 to 5).</param>
    /// <param name="reviewsCount">The number of reviews.</param>
    public void UpdateReputation(double rating, int reviewsCount)
    {
        if (rating is < 0 or > 5) throw new ArgumentException("The rating must be between 0 and 5.", nameof(rating));
        if (reviewsCount < 0)
            throw new ArgumentException("The reviews count cannot be negative.", nameof(reviewsCount));
        Rating = Math.Round(rating, 1);
        ReviewsCount = reviewsCount;
    }

    /// <summary>
    ///     Loads the data of an existing account (used only to import the sample data).
    /// </summary>
    public void ImportProfile(string photoUrl, bool identityVerified, DateOnly? birthDate, string address, string bio,
        DriverLicense? driverLicense, UserPreferences preferences, DateTimeOffset? passwordUpdatedAt)
    {
        PhotoUrl = photoUrl;
        IdentityVerified = identityVerified;
        BirthDate = birthDate;
        Address = address;
        Bio = bio;
        if (IsRenter && driverLicense is not null) DriverLicense = driverLicense;
        Preferences = preferences;
        PasswordUpdatedAt = passwordUpdatedAt ?? PasswordUpdatedAt;
    }

    /// <summary>
    ///     Normalizes an email: trimmed and lowercase.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <returns>The normalized email.</returns>
    /// <exception cref="ArgumentException">When the email is not valid.</exception>
    public static string NormalizeEmail(string? email)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (normalized.Length is 0 or > MaxEmailLength || !MailAddress.TryCreate(normalized, out var address) ||
            address.Address != normalized)
            throw new ArgumentException("The email is not valid.", nameof(email));
        return normalized;
    }

    private static string NormalizeFullName(string? fullName)
    {
        var normalized = (fullName ?? string.Empty).Trim();
        if (normalized.Length == 0) throw new ArgumentException("The full name is required.", nameof(fullName));
        if (normalized.Length > MaxFullNameLength)
            throw new ArgumentException($"The full name must have at most {MaxFullNameLength} characters.",
                nameof(fullName));
        return normalized;
    }
}
