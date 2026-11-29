namespace Veygo.Platform.Reputation.Interfaces.ACL;

/// <summary>
///     Facade the other bounded contexts use to query the Reputation context (anti-corruption layer).
/// </summary>
public interface IReputationContextFacade
{
    /// <summary>
    ///     Gets the average rating (0 when there are no reviews) and the number of reviews received by an owner.
    /// </summary>
    Task<(double Rating, int ReviewsCount)> FetchOwnerRatingSummaryAsync(int ownerId,
        CancellationToken cancellationToken = default);
}
