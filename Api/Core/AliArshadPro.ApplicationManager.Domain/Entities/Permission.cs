using AliArshadPro.ApplicationManager.Common.Enums;

namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Permission : BaseEntity
{
    public string Name { get; set; } = null!;

    public Guid ServiceId { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service Service { get; set; } = null!;

    public string Value { get; set; } = null!;

    public string ApiEndpoint { get; set; } = null!;

    public HttpVerbs HttpVerb { get; set; }

    public virtual ICollection<ApplicationRole> RolePermissions { get; set; } = new HashSet<ApplicationRole>();

    public virtual ICollection<ApplicationUser> UserPermissions { get; set; } = new HashSet<ApplicationUser>();
}