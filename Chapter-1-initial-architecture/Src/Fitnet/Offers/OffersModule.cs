namespace EvolutionaryArchitecture.Fitnet.Offers;

using Infrastructure;

internal static class OffersModule
{
    internal static IServiceCollection AddOffers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOffersModule(configuration);

        return services;
    }

    internal static IApplicationBuilder UseOffers(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseOffersModule();

        return applicationBuilder;
    }
}
