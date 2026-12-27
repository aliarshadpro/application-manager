using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Validators;

public class UpdateSubscriptionPlanValidator : AbstractValidator<UpdateSubscriptionPlanRequest>
{
    private readonly ApplicationDbContext _context;

    public UpdateSubscriptionPlanValidator(ApplicationDbContext context)
    {
        _context = context;

        Include(new CreateSubscriptionPlanValidator(_context));

        RuleFor(c => c.Id)
            .NotEmpty().WithMessage("Id is required")
            .MustAsync(ExistAsync).WithMessage("Subscription plan not found");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.SubscriptionPlans
            .AnyAsync(sp => sp.Id == id, cancellationToken);
    }
}