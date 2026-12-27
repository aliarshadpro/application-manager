using AliArshadPro.ApplicationManager.Domain.Entities;

namespace AliArshadPro.ApplicationManager.Persistence.Configurations;

/// <summary>
/// Entity Framework configuration for Permission
/// </summary>
public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        // Configure the many-to-many relationship between Permission and ApplicationUser
        // using the existing junction table structure but with proper configuration
        builder.HasMany(p => p.UserPermissions)
               .WithMany(u => u.Permissions)
               .UsingEntity<Dictionary<string, object>>(
                   "ApplicationUserPermission",
                   j => j.HasOne<ApplicationUser>().WithMany().HasForeignKey("UserPermissionsId"),
                   j => j.HasOne<Permission>().WithMany().HasForeignKey("PermissionsId"),
                   j =>
                   {
                       j.HasKey("PermissionsId", "UserPermissionsId");
                       j.ToTable("ApplicationUserPermission");
                   });
    }
}