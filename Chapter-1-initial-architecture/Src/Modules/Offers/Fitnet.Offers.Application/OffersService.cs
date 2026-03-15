namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

using Domain;

internal sealed class OffersService(IOfferRepository offerRepository) : IOffersService
{
    public async Task<PrepareOfferResult> PrepareStandardPassExtensionAsync(Guid customerId, DateTimeOffset nowDate, CancellationToken cancellationToken)
    {
        var offer = Offer.PrepareStandardPassExtension(customerId, nowDate);
        await offerRepository.AddAsync(offer, cancellationToken);
        return new PrepareOfferResult(offer.Id, offer.CustomerId);
    }
}
