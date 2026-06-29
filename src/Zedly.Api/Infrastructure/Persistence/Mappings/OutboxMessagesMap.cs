using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zedly.Api.Infrastructure.Persistence.Models;

namespace Zedly.Api.Infrastructure.Persistence.Mappings;

file sealed class OutboxMessagesMap : IEntityTypeConfiguration<OutboxMessages>
{
    public void Configure(EntityTypeBuilder<OutboxMessages> builder)
    {
        builder.ToTable("outbox_messages");

        builder
            .HasKey(om => om.Id)
            .HasName("pk_outbox_messages");

        builder
            .Property(om => om.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder
            .Property(om => om.Type)
            .HasColumnName("type")
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder
            .Property(om => om.Payload)
            .HasColumnName("payload")
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .Property(om => om.OccurredOn)
            .HasColumnName("occurred_on")
            .HasColumnType("timestamptz")
            .ValueGeneratedNever();

        builder
            .Property(om => om.ProcessedOn)
            .HasColumnName("processed_on")
            .HasColumnType("timestamptz");

        builder
            .Property(om => om.Error)
            .HasColumnName("error")
            .HasColumnType("text");

        builder
            .HasIndex(om => om.Type)
            .HasDatabaseName("ix_outbox_messages_type");

        builder
            .HasIndex(om => om.ProcessedOn)
            .HasDatabaseName("ix_outbox_messages_processed_on");
    }
}