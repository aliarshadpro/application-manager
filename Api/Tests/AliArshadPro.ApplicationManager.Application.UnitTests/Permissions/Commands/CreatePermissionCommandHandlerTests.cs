using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Commands;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Commands;

public class CreatePermissionCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidRequest_PersistsPermission()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Test App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Test Service" };
            context.Applications.Add(application);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new CreatePermissionRequest
            {
                Name = "Read Permission",
                ServiceId = service.Id,
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get
            };

            var handler = new CreatePermissionCommandHandler(context, new PermissionMapper());

            var response = await handler.Handle(new CreatePermissionCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            context.Permissions.Should().ContainSingle(p => p.Value == "permissions.read");
        }
    }
}
