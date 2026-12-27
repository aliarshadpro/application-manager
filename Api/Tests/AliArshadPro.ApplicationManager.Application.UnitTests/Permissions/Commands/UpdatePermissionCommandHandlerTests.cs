using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Commands;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Commands;

public class UpdatePermissionCommandHandlerTests
{
    [Fact]
    public async Task Handle_PermissionNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var request = new UpdatePermissionRequest
            {
                Id = Guid.NewGuid(),
                Name = "Updated",
                ServiceId = Guid.NewGuid(),
                Value = "permissions.updated",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Put
            };

            var handler = new UpdatePermissionCommandHandler(context, new PermissionMapper());

            var response = await handler.Handle(new UpdatePermissionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Permission not found.");
        }
    }

    [Fact]
    public async Task Handle_ExistingPermission_UpdatesFields()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Test App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Test Service" };
            var permission = new Permission
            {
                Id = Guid.NewGuid(),
                Name = "Read",
                ServiceId = service.Id,
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get
            };
            context.Applications.Add(application);
            context.Services.Add(service);
            context.Permissions.Add(permission);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new UpdatePermissionRequest
            {
                Id = permission.Id,
                Name = "Updated",
                ServiceId = service.Id,
                Value = "permissions.updated",
                ApiEndpoint = "/permissions/{id}",
                HttpVerb = HttpVerbs.Put
            };

            var handler = new UpdatePermissionCommandHandler(context, new PermissionMapper());

            var response = await handler.Handle(new UpdatePermissionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var updated = await context.Permissions.FindAsync([permission.Id], TestContext.Current.CancellationToken);
            updated!.Name.Should().Be("Updated");
            updated.Value.Should().Be("permissions.updated");
            updated.ApiEndpoint.Should().Be("/permissions/{id}");
            updated.HttpVerb.Should().Be(HttpVerbs.Put);
        }
    }
}
