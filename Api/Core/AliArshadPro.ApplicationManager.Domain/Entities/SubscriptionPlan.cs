namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class SubscriptionPlan : BaseEntity
{
    public string Title { get; set; } = null!;

    public ICollection<Service> Services { get; set; } = new HashSet<Service>();

    public ICollection<TenantSubscription> TenantSubscriptions { get; set; } = new HashSet<TenantSubscription>();
}
