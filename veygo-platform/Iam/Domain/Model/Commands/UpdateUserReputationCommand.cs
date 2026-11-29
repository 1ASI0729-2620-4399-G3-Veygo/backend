namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to refresh the reputation summary of a user from the reviews received (Reputation context).
/// </summary>
public record UpdateUserReputationCommand(int UserId, double Rating, int ReviewsCount);