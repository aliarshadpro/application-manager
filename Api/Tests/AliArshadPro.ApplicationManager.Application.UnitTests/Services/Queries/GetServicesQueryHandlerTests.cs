using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Services.Queries;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Services.Queries;

public class GetServicesQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsServices()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var service = new Service { Id = Guid.NewGuid(), Title = "Service A", ApplicationId = application.Id };

        context.Applications.Add(application);
        context.Services.Add(service);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetServicesQueryHandler(context, new ServiceMapper());
        var response = await handler.Handle(new GetServicesQuery(new Request { PageNumber = 1, PageSize = 10 }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(s => s.Id == service.Id);

        connection.Dispose();
    }

    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersResults()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var application = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App" };
        var match = new Service { Id = Guid.NewGuid(), Title = "Match Service", ApplicationId = application.Id };
        var other = new Service { Id = Guid.NewGuid(), Title = "Other Service", ApplicationId = application.Id };

        context.Applications.Add(application);
        context.Services.AddRange(match, other);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetServicesQueryHandler(context, new ServiceMapper());
        var response = await handler.Handle(new GetServicesQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Match" }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(s => s.Id == match.Id);

        connection.Dispose();
    }
}
