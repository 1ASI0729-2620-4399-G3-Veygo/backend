using Veygo.Platform.Reputation.Interfaces.ACL;

namespace Veygo.Platform.Iam.Application.Internal.OutboundServices;

/// <summary>
///     Outbound service to the Reputation bounded context (anti-corruption layer).
/// </summary>
public class ExternalReputationService(IReputationContextFacade reputationContextFacade)
{
    /// <summary>
    ///     Gets the average rating and the number of reviews received by a user.
    /// </summary>
    public Task<(double Rating, int ReviewsCount)> FetchRatingSummaryAsync(int userId,
        CancellationToken cancellationToken = default) =>
        reputationContextFacade.FetchOwnerRatingSummaryAsync(userId, cancellationToken);
}
