namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure;

using Application;
using BackgroundJobs;
using Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Repositories;

public static class OffersInfrastructureModule
{
    public static IServiceCollection AddOffersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OffersPersistenceOptions>(configuration.GetSection(OffersPersistenceOptions.SectionName));
        services.AddOptionsWithValidateOnStart<OffersPersistenceOptions>();
        services.AddDbContext<OffersPersistence>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider.GetRequiredService<IOptions<OffersPersistenceOptions>>();
            var connectionString = persistenceOptions.Value.Offers;
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "Offers");
            });
        });

        services.AddScoped<IOfferRepository, OfferRepository>();
        services.AddScoped<IOffersService, OffersService>();
        services.AddScoped<IIdempotencyKeyStore, IdempotencyKeyStore>();

        services.AddHostedService<OutboxProcessorService>();

        return services;
    }

    public static IApplicationBuilder UseOffersModule(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseAutomaticMigrations();

        return applicationBuilder;
    }
}
