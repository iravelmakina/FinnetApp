namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

using System.Text.Json;
using Domain;

internal sealed class OffersService(IOfferRepository offerRepository) : IOffersService
{
    public async Task<PrepareOfferResult> PrepareStandardPassExtensionAsync(
        Guid customerId,
        DateTimeOffset nowDate,
        CancellationToken cancellationToken)
    {
        var offer = Offer.PrepareStandardPassExtension(customerId, nowDate);

        var outboxMessage = new OutboxMessageDto(
            "OfferPrepared",
            JsonSerializer.Serialize(new { offer.Id, offer.CustomerId }),
            nowDate);

        await offerRepository.AddAsync(offer, outboxMessage, cancellationToken);
        return new PrepareOfferResult(offer.Id, offer.CustomerId);
    }
}
