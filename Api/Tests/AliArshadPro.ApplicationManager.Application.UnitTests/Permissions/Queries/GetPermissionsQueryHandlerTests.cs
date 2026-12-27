using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Queries;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Queries;

public class GetPermissionsQueryHandlerTests
{
    [Fact]
    public async Task Handle_WithSearch_ReturnsMatchingPermissions()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), Title = "Service", ApplicationId = application.Id };
        var readPermission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = service.Id
        };
        var writePermission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Write",
            Value = "permissions.write",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Post,
            ServiceId = service.Id
        };

        context.Applications.Add(application);
        context.Services.Add(service);
        context.Permissions.AddRange(readPermission, writePermission);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetPermissionsQueryHandler(context, new PermissionMapper());
        var response = await handler.Handle(
            new GetPermissionsQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Read" }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(p => p.Id == readPermission.Id);

        connection.Dispose();
    }
}
