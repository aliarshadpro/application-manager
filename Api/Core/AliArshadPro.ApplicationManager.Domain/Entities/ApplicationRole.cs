using AliArshadPro.ApplicationManager.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class ApplicationRole : IdentityRole<Guid>, ITenant, ISoftDelete, IActive, ICreationAudited, IModificationAudited
{
    public Guid TenantId { get; set; }

    [ForeignKey(nameof(TenantId))]
    public Tenant Tenant { get; set; } = null!;

    public virtual ICollection<Permission> Permissions { get; set; } = new HashSet<Permission>();

    public bool IsDeleted { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Guid? CreatedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public Guid? ModifiedBy { get; set; }
}