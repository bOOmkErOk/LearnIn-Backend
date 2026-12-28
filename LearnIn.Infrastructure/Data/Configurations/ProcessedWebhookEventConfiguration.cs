using LearnIn.Domain.Entities.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearnIn.Infrastructure.Data.Configurations;

public class ProcessedWebhookEventConfiguration : IEntityTypeConfiguration<ProcessedWebhookEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedWebhookEvent> builder)
    {
        builder.HasIndex(e => e.EventId)
            .IsUnique();

        builder.Property(e => e.EventId)
            .IsRequired()
            .HasMaxLength(255);
    }
}