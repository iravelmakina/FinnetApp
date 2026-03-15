namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Repositories;

using Application;
using Database;
using Domain;

internal sealed class OfferRepository(OffersPersistence persistence) : IOfferRepository
{
    public async Task AddAsync(Offer offer, CancellationToken cancellationToken)
    {
        persistence.Offers.Add(offer);
        await persistence.SaveChangesAsync(cancellationToken);
    }
}
