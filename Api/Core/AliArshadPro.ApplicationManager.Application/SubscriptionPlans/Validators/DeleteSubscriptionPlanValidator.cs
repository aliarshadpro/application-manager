using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Commands;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Validators;

public class DeleteSubscriptionPlanValidator : AbstractValidator<DeleteSubscriptionPlanCommand>
{
    private readonly ApplicationDbContext _context;

    public DeleteSubscriptionPlanValidator(ApplicationDbContext context)
    {
        _context = context;

        RuleFor(c => c.Id)
            .NotEmpty().WithMessage("Id is required")
            .MustAsync(ExistAsync).WithMessage("Subscription plan not found")
            .MustAsync(NotBeAssignedToUsersAsync).WithMessage("Cannot delete subscription plan that is assigned to tenant subscriptions");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.SubscriptionPlans
            .AnyAsync(sp => sp.Id == id, cancellationToken);
    }

    private async Task<bool> NotBeAssignedToUsersAsync(Guid id, CancellationToken cancellationToken)
    {
        return !await _context.TenantSubscriptions
            .AnyAsync(ts => ts.SubscriptionPlanId == id, cancellationToken);
    }
}
