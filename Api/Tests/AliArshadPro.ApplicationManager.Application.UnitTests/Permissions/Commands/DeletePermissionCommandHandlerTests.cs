using AliArshadPro.ApplicationManager.Application.Permissions.Commands;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Commands;

public class DeletePermissionCommandHandlerTests
{
    [Fact]
    public async Task Handle_PermissionNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeletePermissionCommandHandler(context);

            var response = await handler.Handle(new DeletePermissionCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Permission not found.");
        }
    }

    [Fact]
    public async Task Handle_ExistingPermission_RemovesPermission()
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

            var handler = new DeletePermissionCommandHandler(context);

            var response = await handler.Handle(new DeletePermissionCommand(permission.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            context.ChangeTracker.Clear();

            var deleted = await context.Permissions.FindAsync([permission.Id], TestContext.Current.CancellationToken);
            deleted.Should().BeNull();

            var softDeleted = await context.Permissions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == permission.Id, TestContext.Current.CancellationToken);
            softDeleted.Should().NotBeNull();
            softDeleted!.IsDeleted.Should().BeTrue();
        }
    }
}
