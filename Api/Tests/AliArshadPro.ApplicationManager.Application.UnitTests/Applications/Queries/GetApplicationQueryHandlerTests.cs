using AliArshadPro.ApplicationManager.Application.Applications.Queries;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Queries;

public class GetApplicationQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetApplicationQueryHandler(context, new ApplicationMapper(), new ServiceMapper(), new PermissionMapper());

            var response = await handler.Handle(new GetApplicationQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Application not found");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsApplicationWithServicesAndPermissions()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            var permission = new Permission
            {
                Id = Guid.NewGuid(),
                Name = "Read",
                Value = "read",
                ApiEndpoint = "/read",
                HttpVerb = HttpVerbs.Get,
                ServiceId = service.Id
            };
            context.Applications.Add(app);
            context.Services.Add(service);
            context.Permissions.Add(permission);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetApplicationQueryHandler(context, new ApplicationMapper(), new ServiceMapper(), new PermissionMapper());

            var response = await handler.Handle(new GetApplicationQuery(app.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Title.Should().Be("App");
            response.Result.Services.Should().ContainSingle(s => s.Title == "Service");
            response.Result.Services.Single().Permissions.Should().ContainSingle(p => p.Name == "Read");
        }
    }
}
