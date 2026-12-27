using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Queries;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Queries;

public class GetPermissionQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenMissing_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var handler = new GetPermissionQueryHandler(context, new PermissionMapper());

        var response = await handler.Handle(new GetPermissionQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeFalse();
        response.Message.Should().Be("Permission not found.");

        connection.Dispose();
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsPermission()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), Title = "Service", ApplicationId = application.Id };
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = service.Id
        };

        context.Applications.Add(application);
        context.Services.Add(service);
        context.Permissions.Add(permission);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetPermissionQueryHandler(context, new PermissionMapper());
        var response = await handler.Handle(new GetPermissionQuery(permission.Id), TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.Id.Should().Be(permission.Id);

        connection.Dispose();
    }
}
