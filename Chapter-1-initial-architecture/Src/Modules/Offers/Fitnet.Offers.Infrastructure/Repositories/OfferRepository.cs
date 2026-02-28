namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Repositories;

using Application;
using Database;
using Domain;

internal sealed class OfferRepository(OffersPersistence persistence) : IOfferRepository
{
    public async Task AddAsync(Offer offer, OutboxMessageDto outboxMessage, CancellationToken cancellationToken)
    {
        persistence.Offers.Add(offer);

        var outbox = OutboxMessage.Create(outboxMessage.Type, outboxMessage.Payload, outboxMessage.CreatedAt);
        persistence.OutboxMessages.Add(outbox);

        var saga = OfferSaga.Start(offer.Id, outboxMessage.CreatedAt);
        persistence.OfferSagas.Add(saga);

        await persistence.SaveChangesAsync(cancellationToken);
    }
}
