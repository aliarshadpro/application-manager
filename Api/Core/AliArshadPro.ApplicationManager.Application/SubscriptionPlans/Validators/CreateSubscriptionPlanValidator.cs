using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Validators;

public class CreateSubscriptionPlanValidator : AbstractValidator<CreateSubscriptionPlanRequest>
{
    private readonly ApplicationDbContext _context;

    public CreateSubscriptionPlanValidator(ApplicationDbContext context)
    {
        _context = context;

        RuleFor(c => c.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters")
            .MustAsync(BeUniqueTitleAsync).WithMessage("A subscription plan with this title already exists");

        When(c => c.ServiceIds != null && c.ServiceIds.Any(), () =>
        {
            RuleFor(c => c.ServiceIds)
                .MustAsync(HaveValidServiceIds).WithMessage("One or more selected services do not exist");
        });
    }

    private async Task<bool> BeUniqueTitleAsync(string title, CancellationToken cancellationToken)
    {
        return !await _context.SubscriptionPlans
            .AnyAsync(sp => sp.Title.ToLower() == title.ToLower(), cancellationToken);
    }

    private async Task<bool> HaveValidServiceIds(List<Guid>? serviceIds, CancellationToken cancellationToken)
    {
        if (serviceIds == null || !serviceIds.Any())
            return true;

        var existingIds = await _context.Services
            .Where(s => serviceIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        return existingIds.Count == serviceIds.Count;
    }
}