namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Tenant : BaseEntity
{
    public string OrganizationName { get; set; } = null!;

    public string Url { get; set; } = null!;

    public Dictionary<object, object> Configurations { get; set; } = [];

    public virtual ICollection<ApplicationUser> Users { get; set; } = [];

    public virtual ICollection<ApplicationRole> Roles { get; set; } = [];

    public virtual ICollection<TenantSubscription> TenantSubscriptions { get; set; } = [];
}
