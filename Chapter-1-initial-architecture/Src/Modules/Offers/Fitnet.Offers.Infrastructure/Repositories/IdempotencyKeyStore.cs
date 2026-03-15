namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Repositories;

using Application;
using Database;
using Microsoft.EntityFrameworkCore;

internal sealed class IdempotencyKeyStore(OffersPersistence persistence) : IIdempotencyKeyStore
{
    public async Task<Guid?> GetResultAsync(string key, CancellationToken cancellationToken)
    {
        var idempotencyKey = await persistence.IdempotencyKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Key == key, cancellationToken);

        return idempotencyKey?.Result;
    }

    public async Task StoreAsync(string key, Guid result, DateTimeOffset createdAt, CancellationToken cancellationToken)
    {
        var idempotencyKey = IdempotencyKey.Create(key, result, createdAt);
        persistence.IdempotencyKeys.Add(idempotencyKey);
        await persistence.SaveChangesAsync(cancellationToken);
    }
}
