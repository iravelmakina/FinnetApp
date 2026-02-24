namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

public interface IOffersService
{
    Task<PrepareOfferResult> PrepareStandardPassExtensionAsync(Guid customerId, DateTimeOffset nowDate, CancellationToken cancellationToken);
}

public sealed record PrepareOfferResult(Guid OfferId, Guid CustomerId);
