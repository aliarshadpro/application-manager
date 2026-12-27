using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for ApplicationRole
/// </summary>
public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {
        // Configure the many-to-many relationship between ApplicationRole and Permission
        // using the existing junction table structure but with proper configuration
        builder.HasMany(r => r.Permissions)
               .WithMany(p => p.RolePermissions)
               .UsingEntity<Dictionary<string, object>>(
                   "ApplicationRolePermission",
                   j => j.HasOne<Permission>().WithMany().HasForeignKey("PermissionsId"),
                   j => j.HasOne<ApplicationRole>().WithMany().HasForeignKey("RolePermissionsId"),
                   j =>
                   {
                       j.HasKey("PermissionsId", "RolePermissionsId");
                       j.ToTable("ApplicationRolePermission");
                   });
    }
}