namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

using Domain;

public interface IOfferRepository
{
    Task AddAsync(Offer offer, CancellationToken cancellationToken);
}
