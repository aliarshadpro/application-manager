using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.Applications;

public class ApplicationDeletionIntegrationTests
{
    [Fact]
    public async Task DeleteApplication_SoftDeletesEntity()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var mapper = new ApplicationMapper();
        var createHandler = new CreateApplicationCommandHandler(context, mapper);
        var createResponse = await createHandler.Handle(
            new CreateApplicationCommand(new CreateApplicationRequest { Title = "Delete Me" }),
            TestContext.Current.CancellationToken);

        createResponse.IsSuccess.Should().BeTrue();

        var applicationId = await context.Applications.Select(a => a.Id).SingleAsync(TestContext.Current.CancellationToken);

        var deleteHandler = new DeleteApplicationCommandHandler(context);
        var deleteResponse = await deleteHandler.Handle(new DeleteApplicationCommand(applicationId), TestContext.Current.CancellationToken);

        deleteResponse.IsSuccess.Should().BeTrue();

        var visible = await context.Applications.SingleOrDefaultAsync(a => a.Id == applicationId, TestContext.Current.CancellationToken);
        visible.Should().BeNull();

        var deleted = await context.Applications.IgnoreQueryFilters()
            .SingleOrDefaultAsync(a => a.Id == applicationId, TestContext.Current.CancellationToken);

        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
    }
}
