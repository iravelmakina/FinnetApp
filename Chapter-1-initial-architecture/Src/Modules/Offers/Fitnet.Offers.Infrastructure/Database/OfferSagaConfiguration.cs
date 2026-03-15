namespace EvolutionaryArchitecture.Fitnet.Offers.Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class OfferSagaConfiguration : IEntityTypeConfiguration<OfferSaga>
{
    public void Configure(EntityTypeBuilder<OfferSaga> builder)
    {
        builder.ToTable("OfferSagas");
        builder.HasKey(x => x.SagaId);
        builder.Property(x => x.CorrelationId).IsRequired();
        builder.Property(x => x.Status).IsRequired().HasConversion<string>();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => x.CorrelationId).IsUnique();
    }
}
