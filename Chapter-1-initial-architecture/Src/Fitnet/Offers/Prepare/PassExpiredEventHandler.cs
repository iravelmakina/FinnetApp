namespace EvolutionaryArchitecture.Fitnet.Offers.Prepare;

using Application;
using Common.Events;
using Common.Events.EventBus;
using Passes.MarkPassAsExpired.Events;

internal sealed class PassExpiredEventHandler(
    IEventBus eventBus,
    IOffersService offersService,
    TimeProvider timeProvider) : IIntegrationEventHandler<PassExpiredEvent>
{
    public async Task Handle(PassExpiredEvent @event, CancellationToken cancellationToken)
    {
        var nowDate = timeProvider.GetUtcNow();
        var result = await offersService.PrepareStandardPassExtensionAsync(@event.CustomerId, nowDate, cancellationToken);

        var offerPreparedEvent = OfferPrepareEvent.Create(result.OfferId, result.CustomerId, timeProvider.GetUtcNow());
        await eventBus.PublishAsync(offerPreparedEvent, cancellationToken);
    }
}
