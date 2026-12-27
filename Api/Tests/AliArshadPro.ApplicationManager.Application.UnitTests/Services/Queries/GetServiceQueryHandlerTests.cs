using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Services.Queries;

public class GetServiceQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new GetServiceQueryHandler(context, new ServiceMapper());

            var response = await handler.Handle(new GetServiceQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
        }
    }

    [Fact]
    public async Task Handle_WhenFound_ReturnsService()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetServiceQueryHandler(context, new ServiceMapper());

            var response = await handler.Handle(new GetServiceQuery(service.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Title.Should().Be("Service");
        }
    }
}
