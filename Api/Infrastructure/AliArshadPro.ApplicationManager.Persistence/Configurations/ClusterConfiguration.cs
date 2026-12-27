using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Persistence.Configurations;

public sealed class ClusterConfiguration : IEntityTypeConfiguration<Cluster>
{
    public void Configure(EntityTypeBuilder<Cluster> builder)
    {
        builder.ToTable("Clusters");

        builder.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.DestinationAddress)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(c => c.SwaggerPrefixPath)
            .HasMaxLength(256);

        builder.Property(c => c.SwaggerMetadataPath)
            .HasMaxLength(512);
    }
}
