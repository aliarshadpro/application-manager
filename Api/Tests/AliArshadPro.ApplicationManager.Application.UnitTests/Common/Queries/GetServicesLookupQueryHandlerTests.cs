using AliArshadPro.ApplicationManager.Application.Common.Queries;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Common.Queries;

public class GetServicesLookupQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenApplicationIdProvided_FiltersResults()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var appA = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "AppA" };
            var appB = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "AppB" };
            var serviceA = new Service { Id = Guid.NewGuid(), ApplicationId = appA.Id, Title = "ServiceA" };
            var serviceB = new Service { Id = Guid.NewGuid(), ApplicationId = appB.Id, Title = "ServiceB" };
            context.Applications.AddRange(appA, appB);
            context.Services.AddRange(serviceA, serviceB);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetServicesLookupQueryHandler(context);

            var response = await handler.Handle(new GetServicesLookupQuery(appA.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().ContainSingle(r => r.Id == serviceA.Id);
        }
    }

    [Fact]
    public async Task Handle_WhenNoApplicationId_ReturnsAllActive()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var appA = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "AppA" };
            var appB = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "AppB" };
            var serviceA = new Service { Id = Guid.NewGuid(), ApplicationId = appA.Id, Title = "ServiceA", IsActive = true, IsDeleted = false };
            var serviceB = new Service { Id = Guid.NewGuid(), ApplicationId = appB.Id, Title = "ServiceB", IsActive = true, IsDeleted = false };
            var serviceInactive = new Service { Id = Guid.NewGuid(), ApplicationId = appA.Id, Title = "Inactive", IsActive = false, IsDeleted = false };
            context.Applications.AddRange(appA, appB);
            context.Services.AddRange(serviceA, serviceB, serviceInactive);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var handler = new GetServicesLookupQueryHandler(context);

            var response = await handler.Handle(new GetServicesLookupQuery(null), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            response.Result.Should().HaveCount(2);
        }
    }
}
