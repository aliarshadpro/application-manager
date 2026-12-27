using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetPermissionsLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNoServiceId_ReturnsActivePermissionsOrderedByName()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var (serviceA, serviceB) = await SeedServicesAsync(context);

            context.Permissions.AddRange(
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "B",
                    Value = "perm.b",
                    ApiEndpoint = "/b",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = serviceA.Id
                },
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "A",
                    Value = "perm.a",
                    ApiEndpoint = "/a",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = serviceB.Id
                },
                new Permission
                {
                    Id = Guid.NewGuid(),
                    Name = "Inactive",
                    Value = "perm.inactive",
                    ApiEndpoint = "/inactive",
                    HttpVerb = HttpVerbs.Get,
                    ServiceId = serviceA.Id,
                    IsActive = false
                });
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetPermissionsLookupQueryHandler(context);

            var response = await handler.Handle(new GetPermissionsLookupQuery(null), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Select(x => x.Name).Should().Equal("A", "B");
        }
    }

    [Fact]
    public async Task Handle_WhenServiceIdProvided_FiltersPermissions()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var (serviceA, serviceB) = await SeedServicesAsync(context);

            var permA = new Permission
            {
                Id = Guid.NewGuid(),
                Name = "A",
                Value = "perm.a",
                ApiEndpoint = "/a",
                HttpVerb = HttpVerbs.Get,
                ServiceId = serviceA.Id
            };
            var permB = new Permission
            {
                Id = Guid.NewGuid(),
                Name = "B",
                Value = "perm.b",
                ApiEndpoint = "/b",
                HttpVerb = HttpVerbs.Get,
                ServiceId = serviceB.Id
            };
            context.Permissions.AddRange(permA, permB);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetPermissionsLookupQueryHandler(context);

            var response = await handler.Handle(new GetPermissionsLookupQuery(serviceA.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(x => x.Id == permA.Id);
        }
    }

    private static async Task<(Service ServiceA, Service ServiceB)> SeedServicesAsync(
        ApplicationDbContext context)
    {
        var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Test App" };
        var serviceA = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Service A" };
        var serviceB = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Service B" };

        context.Applications.Add(application);
        context.Services.AddRange(serviceA, serviceB);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        return (serviceA, serviceB);
    }
}
