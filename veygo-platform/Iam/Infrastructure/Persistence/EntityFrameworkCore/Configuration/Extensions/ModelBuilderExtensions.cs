using Microsoft.EntityFrameworkCore;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace Veygo.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     EF Core model configuration of the IAM bounded context.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the IAM mappings.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyIamConfiguration(this ModelBuilder builder)
    {
        builder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);
            user.Property(u => u.Id).IsRequired().ValueGeneratedOnAdd();
            user.Property(u => u.FullName).IsRequired().HasMaxLength(User.MaxFullNameLength);
            user.Property(u => u.Email).IsRequired().HasMaxLength(User.MaxEmailLength);
            user.Property(u => u.PasswordHash).IsRequired().HasMaxLength(100);
            user.Property(u => u.Role).IsRequired().HasConversion<string>().HasMaxLength(20);
            user.Property(u => u.Phone).HasMaxLength(30);
            user.Property(u => u.DocumentNumber).HasMaxLength(20);
            user.Property(u => u.District).HasMaxLength(60);
            user.Property(u => u.OwnerType).HasConversion<string>().HasMaxLength(20);
            user.Property(u => u.PhotoUrl).HasColumnType("longtext");
            user.Property(u => u.Rating).IsRequired();
            user.Property(u => u.ReviewsCount).IsRequired();
            user.Property(u => u.BirthDate).HasDateConversion();
            user.Property(u => u.Address).HasMaxLength(200);
            user.Property(u => u.Bio).HasMaxLength(User.MaxBioLength);
            user.Ignore(u => u.IsOwner);
            user.Ignore(u => u.IsRenter);

            user.OwnsOne(u => u.DriverLicense, license =>
            {
                license.Property(l => l.Number).HasColumnName("driver_license_number").HasMaxLength(20);
                license.Property(l => l.Category).HasColumnName("driver_license_category").HasMaxLength(10);
                license.Property(l => l.IssuedAt).HasColumnName("driver_license_issued_at").HasDateConversion();
                license.Property(l => l.ExpiresAt).HasColumnName("driver_license_expires_at").HasDateConversion();
                license.Property(l => l.Verified).HasColumnName("driver_license_verified");
            });

            user.OwnsOne(u => u.Preferences, preferences =>
            {
                preferences.Property(p => p.Notifications).HasColumnName("preferences_notifications");
                preferences.Property(p => p.Promotions).HasColumnName("preferences_promotions");
                preferences.Property(p => p.TwoFactor).HasColumnName("preferences_two_factor");
                preferences.Property(p => p.DarkMode).HasColumnName("preferences_dark_mode");
            });
            user.Navigation(u => u.Preferences).IsRequired();

            user.HasIndex(u => u.Email).IsUnique();
        });
    }
}
