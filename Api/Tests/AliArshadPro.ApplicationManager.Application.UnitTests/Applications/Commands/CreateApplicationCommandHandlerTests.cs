using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Commands;

public class CreateApplicationCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesApplication()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new CreateApplicationCommandHandler(context, new ApplicationMapper());
            var request = new CreateApplicationRequest { Title = "New App" };

            var response = await handler.Handle(new CreateApplicationCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var created = await context.Applications.SingleAsync(a => a.Title == "New App", TestContext.Current.CancellationToken);
            created.Should().NotBeNull();
        }
    }
}
