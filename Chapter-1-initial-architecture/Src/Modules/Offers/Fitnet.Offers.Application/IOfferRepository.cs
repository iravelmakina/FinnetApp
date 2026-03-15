namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

using Domain;

public interface IOfferRepository
{
    Task AddAsync(Offer offer, OutboxMessageDto outboxMessage, CancellationToken cancellationToken);
}

public sealed record OutboxMessageDto(string Type, string Payload, DateTimeOffset CreatedAt);
