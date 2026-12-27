using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetGroupedServicesLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_FiltersManagerApplicationAndService()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var appManager = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Manager" };
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var managerService = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Manager" };
            var billingService = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Billing" };
            context.Applications.AddRange(appManager, app);
            context.Services.AddRange(managerService, billingService);
            context.Permissions.Add(new Permission
            {
                Id = Guid.NewGuid(),
                Name = "Read",
                Value = "read",
                ApiEndpoint = "/read",
                HttpVerb = HttpVerbs.Get,
                ServiceId = billingService.Id
            });
            context.SubscriptionPlans.Add(new SubscriptionPlan
            {
                Id = Guid.NewGuid(),
                Title = "Plan",
                Services = new List<Service> { billingService }
            });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetGroupedServicesLookupQueryHandler(context);

            var response = await handler.Handle(new GetGroupedServicesLookupQuery(), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(r => r.ApplicationName == "App");
            response.Result[0].Services.Should().ContainSingle(s => s.Name == "Billing");
            response.Result[0].Services[0].PermissionsCount.Should().Be(1);
            response.Result[0].Services[0].SubscriptionPlansCount.Should().Be(1);
        }
    }
}
