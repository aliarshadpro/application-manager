using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Commands;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Services.Commands;

public class ServiceCommandHandlerTests
{
    [Fact]
    public async Task CreateService_CreatesService()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            context.Applications.Add(app);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new CreateServiceCommandHandler(context, new ServiceMapper());
            var request = new CreateServiceRequest { ApplicationId = app.Id, Title = "Service" };

            var response = await handler.Handle(new CreateServiceCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var created = await context.Services.SingleAsync(s => s.Title == "Service", TestContext.Current.CancellationToken);
            created.ApplicationId.Should().Be(app.Id);
        }
    }

    [Fact]
    public async Task UpdateService_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new UpdateServiceCommandHandler(context, new ServiceMapper());
            var request = new UpdateServiceRequest { Id = Guid.NewGuid(), ApplicationId = Guid.NewGuid(), Title = "Service" };

            var response = await handler.Handle(new UpdateServiceCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Service not found");
        }
    }

    [Fact]
    public async Task UpdateService_WhenFound_UpdatesService()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Old" };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            context.ChangeTracker.Clear();

            var handler = new UpdateServiceCommandHandler(context, new ServiceMapper());
            var request = new UpdateServiceRequest { Id = service.Id, ApplicationId = app.Id, Title = "New" };

            var response = await handler.Handle(new UpdateServiceCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var updated = await context.Services.SingleAsync(s => s.Id == service.Id, TestContext.Current.CancellationToken);
            updated.Title.Should().Be("New");
        }
    }

    [Fact]
    public async Task DeleteService_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteServiceCommandHandler(context);

            var response = await handler.Handle(new DeleteServiceCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
        }
    }

    [Fact]
    public async Task DeleteService_WhenFound_DeletesService()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteServiceCommandHandler(context);

            var response = await handler.Handle(new DeleteServiceCommand(service.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            (await context.Services.AnyAsync(s => s.Id == service.Id, TestContext.Current.CancellationToken)).Should().BeFalse();
        }
    }
}
