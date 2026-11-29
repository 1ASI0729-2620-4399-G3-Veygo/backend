using Veygo.Platform.Reputation.Application.QueryServices;
using Veygo.Platform.Reputation.Domain.Model.Queries;

namespace Veygo.Platform.Reputation.Interfaces.ACL.Internal;

/// <summary>
///     Implementation of <see cref="IReputationContextFacade" />.
/// </summary>
public class ReputationContextFacade(IReviewQueryService reviewQueryService) : IReputationContextFacade
{
    /// <inheritdoc />
    public async Task<(double Rating, int ReviewsCount)> FetchOwnerRatingSummaryAsync(int ownerId,
        CancellationToken cancellationToken = default)
    {
        var reviews = (await reviewQueryService.Handle(new GetReviewsByOwnerIdQuery(ownerId), cancellationToken))
            .ToList();
        return reviews.Count == 0 ? (0, 0) : (Math.Round(reviews.Average(review => review.Rating), 1), reviews.Count);
    }
}
