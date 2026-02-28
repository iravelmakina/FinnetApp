namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.BackgroundJobs;

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

[SuppressMessage("Performance", "CA1848:Use the LoggerMessage delegates", Justification = "Acceptable for practice exercise")]
internal sealed class OutboxProcessorService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<OutboxProcessorService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing outbox messages");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var persistence = scope.ServiceProvider.GetRequiredService<OffersPersistence>();

        var unprocessedMessages = await persistence.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .Take(100)
            .ToListAsync(cancellationToken);

        if (unprocessedMessages.Count == 0)
        {
            return;
        }

        foreach (var message in unprocessedMessages)
        {
            logger.LogInformation(
                "Processing outbox message: Type={Type}, Payload={Payload}",
                message.Type,
                message.Payload);

            var offerId = ExtractOfferIdFromPayload(message.Payload);
            if (!offerId.HasValue)
            {
                logger.LogWarning("Failed to extract OfferId from payload, marking as processed: {Payload}", message.Payload);
                message.ProcessedAt = DateTimeOffset.UtcNow; // Bad data won't fix itself
                continue;
            }

            var saga = await persistence.OfferSagas
                .FirstOrDefaultAsync(s => s.CorrelationId == offerId.Value, cancellationToken);

            if (saga is null)
            {
                logger.LogWarning("Saga not found for OfferId {OfferId}, marking as processed", offerId);
                message.ProcessedAt = DateTimeOffset.UtcNow; // Saga doesn't exist, won't appear on retry
                continue;
            }

            if (saga.Status == SagaStatus.Completed)
            {
                logger.LogInformation("Saga {SagaId} already completed, skipping", saga.SagaId);
                message.ProcessedAt = DateTimeOffset.UtcNow; // Idempotent
                continue;
            }

            saga.Complete(DateTimeOffset.UtcNow);
            logger.LogInformation("Saga {SagaId} completed for Offer {OfferId}", saga.SagaId, offerId);
            message.ProcessedAt = DateTimeOffset.UtcNow;
        }

        await persistence.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Processed {Count} outbox messages", unprocessedMessages.Count);
    }

    private static Guid? ExtractOfferIdFromPayload(string payload)
    {
        try
        {
            var json = JsonDocument.Parse(payload);
            if (json.RootElement.TryGetProperty("Id", out var idElement))
            {
                return Guid.Parse(idElement.GetString()!);
            }
        }
        catch (JsonException)
        {
            // Invalid JSON - permanent failure, caller will log and mark as processed
        }
        catch (FormatException)
        {
            // Invalid GUID - permanent failure, caller will log and mark as processed
        }

        return null;
    }
}
