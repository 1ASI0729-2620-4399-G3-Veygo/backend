using Veygo.Platform.Iam.Application.CommandServices;
using Veygo.Platform.Iam.Application.Internal.OutboundServices;
using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Reputation.Domain.Model.Events;
using Veygo.Platform.Shared.Application.Internal.EventHandlers;

namespace Veygo.Platform.Iam.Application.Internal.EventHandlers;

/// <summary>
///     Reacts to <see cref="ReviewCreatedEvent" /> raised by the Reputation context: it refreshes the rating and
///     the number of reviews of the reviewed owner.
/// </summary>
/// <remarks>
///     The event is dispatched while the review is still being saved, so the update runs in its own scope (its
///     own <c>AppDbContext</c>) to avoid starting a second operation on the same context.
/// </remarks>
public class ReviewCreatedEventHandler(
    IServiceScopeFactory scopeFactory,
    ILogger<ReviewCreatedEventHandler> logger)
    : IEventHandler<ReviewCreatedEvent>
{
    /// <inheritdoc />
    public async Task Handle(ReviewCreatedEvent domainEvent, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var reputationService = scope.ServiceProvider.GetRequiredService<ExternalReputationService>();
        var userCommandService = scope.ServiceProvider.GetRequiredService<IUserCommandService>();

        var (rating, reviewsCount) =
            await reputationService.FetchRatingSummaryAsync(domainEvent.OwnerId, cancellationToken);
        var result = await userCommandService.Handle(
            new UpdateUserReputationCommand(domainEvent.OwnerId, rating, reviewsCount), cancellationToken);

        if (result.IsFailure)
            logger.LogWarning("The reputation of user {UserId} was not updated: {Error}", domainEvent.OwnerId,
                result.Error.Code);
    }
}