using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Commands;

public class DeleteApplicationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteApplicationCommandHandler(context);

            var response = await handler.Handle(new DeleteApplicationCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Application not found");
        }
    }

    [Fact]
    public async Task Handle_WhenFound_DeletesApplication()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            context.Applications.Add(app);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new DeleteApplicationCommandHandler(context);

            var response = await handler.Handle(new DeleteApplicationCommand(app.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var exists = await context.Applications.AnyAsync(a => a.Id == app.Id, TestContext.Current.CancellationToken);
            exists.Should().BeFalse();
        }
    }
}
