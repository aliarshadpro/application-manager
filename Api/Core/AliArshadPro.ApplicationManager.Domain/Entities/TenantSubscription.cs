using AliArshadPro.ApplicationManager.Domain.Common;

namespace AliArshadPro.ApplicationManager.Domain.Entities;

/// <summary>
/// Represents a tenant's purchased subscription plan that can be assigned to users.
/// </summary>
public class TenantSubscription : BaseEntity, ITenant
{
    public Guid TenantId { get; set; }

    [ForeignKey(nameof(TenantId))]
    public Tenant Tenant { get; set; } = null!;

    public Guid SubscriptionPlanId { get; set; }

    [ForeignKey(nameof(SubscriptionPlanId))]
    public SubscriptionPlan SubscriptionPlan { get; set; } = null!;

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;

    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Optional seat limit for the purchase; null means unlimited.
    /// </summary>
    public int? MaxSeats { get; set; }

    public virtual ICollection<ApplicationUser> AssignedUsers { get; set; } = new HashSet<ApplicationUser>();
}
