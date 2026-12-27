namespace AliArshadPro.ApplicationManager.Domain.Entities;

public class Service : BaseEntity
{
    public Guid ApplicationId { get; set; }

    [ForeignKey(nameof(ApplicationId))]
    public Application Application { get; set; } = null!;

    public string Title { get; set; } = null!;

    public virtual ICollection<Permission> Permissions { get; set; } = new HashSet<Permission>();

    public virtual ICollection<SubscriptionPlan> SubscriptionPlans { get; set; } = new HashSet<SubscriptionPlan>();

    public virtual ICollection<Route> Routes { get; set; } = new HashSet<Route>();
}
