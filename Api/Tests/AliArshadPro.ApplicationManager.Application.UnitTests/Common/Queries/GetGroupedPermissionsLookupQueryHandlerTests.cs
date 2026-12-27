using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetGroupedPermissionsLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenExcludeManager_ReturnsNonManagerServices()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var managerService = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Manager" };
            var billingService = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Billing" };
            context.Applications.Add(application);
            context.Services.AddRange(managerService, billingService);
            context.Permissions.AddRange(
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "Read",
                    Value = "read",
                    ApiEndpoint = "/read",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = managerService.Id
                },
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "Write",
                    Value = "write",
                    ApiEndpoint = "/write",
                    HttpVerb = HttpVerbs.Post,
                    ServiceId = billingService.Id
                });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetGroupedPermissionsLookupQueryHandler(context);

            var response = await handler.Handle(new GetGroupedPermissionsLookupQuery(false), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle();
            response.Result[0].Services.Should().ContainSingle(s => s.ServiceName == "Billing");
        }
    }

    [Fact]
    public async Task Handle_WhenIncludeManager_ReturnsManagerServicesOnly()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var managerService = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Manager" };
            var otherService = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Other" };
            context.Applications.Add(application);
            context.Services.AddRange(managerService, otherService);
            context.Permissions.AddRange(
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "Read",
                    Value = "read",
                    ApiEndpoint = "/read",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = managerService.Id
                },
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "Write",
                    Value = "write",
                    ApiEndpoint = "/write",
                    HttpVerb = HttpVerbs.Post,
                    ServiceId = otherService.Id
                });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetGroupedPermissionsLookupQueryHandler(context);

            var response = await handler.Handle(new GetGroupedPermissionsLookupQuery(true), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle();
            response.Result[0].Services.Should().ContainSingle(s => s.ServiceName == "Manager");
        }
    }
}
