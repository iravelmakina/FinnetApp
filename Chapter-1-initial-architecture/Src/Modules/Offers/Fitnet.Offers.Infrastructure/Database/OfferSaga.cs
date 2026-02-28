namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Database;

internal sealed class OfferSaga
{
    public Guid SagaId { get; init; }
    public Guid CorrelationId { get; init; }
    public SagaStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }

    private OfferSaga() { }

    internal static OfferSaga Start(Guid correlationId, DateTimeOffset createdAt) =>
        new()
        {
            SagaId = Guid.NewGuid(),
            CorrelationId = correlationId,
            Status = SagaStatus.Started,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };

    internal void Complete(DateTimeOffset updatedAt)
    {
        Status = SagaStatus.Completed;
        UpdatedAt = updatedAt;
    }

    internal void Fail(DateTimeOffset updatedAt)
    {
        Status = SagaStatus.Failed;
        UpdatedAt = updatedAt;
    }
}
