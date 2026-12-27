using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Persistence.Configurations;

public sealed class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.ToTable("Routes");

        builder.Property(r => r.RouteKey)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(r => r.RouteKey)
            .IsUnique();

        builder.Property(r => r.MatchPath)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(r => r.AllowedMethods)
            .HasMaxLength(128);

        builder.Property(r => r.PathPrefixToRemove)
            .HasMaxLength(128);

        builder.Property(r => r.Order)
            .HasDefaultValue(0);

        builder.HasOne(r => r.Cluster)
            .WithMany(c => c.Routes)
            .HasForeignKey(r => r.ClusterId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
