namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.BackgroundJobs;

using System.Diagnostics.CodeAnalysis;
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

            message.ProcessedAt = DateTimeOffset.UtcNow;
        }

        await persistence.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Processed {Count} outbox messages", unprocessedMessages.Count);
    }
}
