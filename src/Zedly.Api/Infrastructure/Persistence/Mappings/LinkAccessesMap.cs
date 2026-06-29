using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zedly.Api.Infrastructure.Persistence.Models;

namespace Zedly.Api.Infrastructure.Persistence.Mappings;

file sealed class LinkAccessesMap : IEntityTypeConfiguration<LinkAccesses>
{
    public void Configure(EntityTypeBuilder<LinkAccesses> builder)
    {
        builder.ToTable("link_accesses");

        builder
            .HasKey(la => la.Id)
            .HasName("pk_link_accesses");

        builder
            .Property(e => e.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder
            .Property(la => la.Shortcode)
            .HasColumnName("shortcode")
            .HasColumnType("varchar(10)")
            .IsRequired();

        builder
            .Property(la => la.ClickedAt)
            .HasColumnName("clicked_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder
            .Property(la => la.ProcessedAt)
            .HasColumnName("processed_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder
            .Property(la => la.Referrer)
            .HasColumnName("referrer")
            .HasColumnType("text");

        builder
            .Property(la => la.UserAgent)
            .HasColumnName("user_agent")
            .HasColumnType("text");

        builder
            .Property(la => la.IpAddress)
            .HasColumnName("ip_address")
            .HasColumnType("varchar(45)");

        builder
            .Property(la => la.DeviceType)
            .HasColumnName("device_type")
            .HasColumnType("varchar(20)");

        builder
            .Property(la => la.OS)
            .HasColumnName("os")
            .HasColumnType("varchar(50)");

        builder
            .Property(la => la.Browser)
            .HasColumnName("browser")
            .HasColumnType("varchar(50)");

        builder
            .Property(la => la.GeoCountry)
            .HasColumnName("geo_country")
            .HasColumnType("varchar(100)");

        builder
            .Property(la => la.GeoCity)
            .HasColumnName("geo_city")
            .HasColumnType("varchar(100)");

        builder
            .Property(la => la.ClickedUrl)
            .HasColumnName("clicked_url")
            .HasColumnType("text");

        builder
            .HasOne(la => la.Link)
            .WithMany(l => l.Accesses)
            .HasForeignKey(la => la.Shortcode)
            .HasConstraintName("fk_link_accesses_links")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
