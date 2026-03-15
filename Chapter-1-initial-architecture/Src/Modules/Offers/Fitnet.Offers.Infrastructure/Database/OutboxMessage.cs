namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Database;

internal sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Payload { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }

    private OutboxMessage() { }

    internal static OutboxMessage Create(string type, string payload, DateTimeOffset createdAt) =>
        new()
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            CreatedAt = createdAt,
            ProcessedAt = null
        };
}
