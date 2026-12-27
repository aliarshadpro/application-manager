using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Commands;

public class UpdateApplicationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new UpdateApplicationCommandHandler(context, new ApplicationMapper());
            var request = new UpdateApplicationRequest { Id = Guid.NewGuid(), Title = "Missing" };

            var response = await handler.Handle(new UpdateApplicationCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Application not found");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_UpdatesApplication()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Old App" };
            context.Applications.Add(app);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            context.ChangeTracker.Clear();

            var handler = new UpdateApplicationCommandHandler(context, new ApplicationMapper());
            var request = new UpdateApplicationRequest { Id = app.Id, Title = "Updated App" };

            var response = await handler.Handle(new UpdateApplicationCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var updated = await context.Applications.SingleAsync(a => a.Id == app.Id, TestContext.Current.CancellationToken);
            updated.Title.Should().Be("Updated App");
        }
    }
}
