using AliArshadPro.ApplicationManager.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>, ITenant, ISoftDelete, IActive, ICreationAudited, IModificationAudited
{
    public override Guid Id { get; set; } = Guid.NewGuid();
    public string? FirstName { get; set; } = null!;
    public string? LastName { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public Guid TenantId { get; set; }

    [ForeignKey(nameof(TenantId))]
    public Tenant Tenant { get; set; } = null!;

    [ForeignKey(nameof(TenantSubscription))]
    public Guid? TenantSubscriptionId { get; set; }

    public TenantSubscription? TenantSubscription { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = new HashSet<Permission>();

    public DateTime? LastLogin { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedDate { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public Guid? ModifiedBy { get; set; }
}
