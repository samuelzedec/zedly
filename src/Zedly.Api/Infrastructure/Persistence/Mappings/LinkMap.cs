using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zedly.Api.Infrastructure.Persistence.Models;

namespace Zedly.Api.Infrastructure.Persistence.Mappings;

file sealed class LinkMap : IEntityTypeConfiguration<Link>
{
    public void Configure(EntityTypeBuilder<Link> builder)
    {
        builder.ToTable("links");

        builder
            .HasKey(link => link.Shortcode)
            .HasName("pk_links");

        builder
            .Property(link => link.Shortcode)
            .HasColumnName("shortcode")
            .HasColumnType("varchar(10)")
            .ValueGeneratedNever()
            .IsRequired();

        builder
            .Property(link => link.OriginalUrl)
            .HasColumnName("original_url")
            .HasColumnType("text")
            .IsRequired();

        builder
            .Property(link => link.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();
    }
}