namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Database;

internal sealed class IdempotencyKey
{
    public string Key { get; init; } = string.Empty;
    public Guid Result { get; init; }
    public DateTimeOffset CreatedAt { get; init; }

    private IdempotencyKey()
    {
    }

    internal static IdempotencyKey Create(string key, Guid result, DateTimeOffset createdAt) =>
        new()
        {
            Key = key,
            Result = result,
            CreatedAt = createdAt
        };
}
