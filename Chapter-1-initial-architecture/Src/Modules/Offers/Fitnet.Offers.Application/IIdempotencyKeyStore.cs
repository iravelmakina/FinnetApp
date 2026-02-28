namespace EvolutionaryArchitecture.Fitnet.Offers.Application;

public interface IIdempotencyKeyStore
{
    Task<Guid?> GetResultAsync(string key, CancellationToken cancellationToken);
    Task StoreAsync(string key, Guid result, DateTimeOffset createdAt, CancellationToken cancellationToken);
}
