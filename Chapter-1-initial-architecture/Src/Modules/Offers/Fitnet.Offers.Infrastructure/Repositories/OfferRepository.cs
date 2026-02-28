namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Repositories;

using Application;
using Database;
using Domain;
using Outbox;

internal sealed class OfferRepository(OffersPersistence persistence) : IOfferRepository
{
    public async Task AddAsync(Offer offer, OutboxMessageDto outboxMessage, CancellationToken cancellationToken)
    {
        persistence.Offers.Add(offer);

        var outbox = OutboxMessage.Create(outboxMessage.Type, outboxMessage.Payload, outboxMessage.CreatedAt);
        persistence.OutboxMessages.Add(outbox);

        await persistence.SaveChangesAsync(cancellationToken);
    }
}
