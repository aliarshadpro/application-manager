using AliArshadPro.ApplicationManager.Application.Applications.Queries;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Common.Models.Requests;
using FluentAssertions;
using ApplicationEntity = AliArshadPro.ApplicationManager.Domain.Entities.Application;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Applications.Queries;

public class GetApplicationsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsApplications()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var app = new ApplicationEntity { Id = Guid.NewGuid(), Title = "App A" };
        context.Applications.Add(app);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetApplicationsQueryHandler(context, new ApplicationMapper());
        var response = await handler.Handle(new GetApplicationsQuery(new Request { PageNumber = 1, PageSize = 10 }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(a => a.Id == app.Id);

        connection.Dispose();
    }

    [Fact]
    public async Task Handle_WhenSearchProvided_FiltersResults()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        var match = new ApplicationEntity { Id = Guid.NewGuid(), Title = "Match App" };
        var other = new ApplicationEntity { Id = Guid.NewGuid(), Title = "Other App" };
        context.Applications.AddRange(match, other);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var handler = new GetApplicationsQueryHandler(context, new ApplicationMapper());
        var response = await handler.Handle(new GetApplicationsQuery(new Request { PageNumber = 1, PageSize = 10, Search = "Match" }),
            TestContext.Current.CancellationToken);

        response.IsSuccess.Should().BeTrue();
        response.Result.TotalRecords.Should().Be(1);
        response.Result.Data.Should().ContainSingle(a => a.Id == match.Id);

        connection.Dispose();
    }
}
