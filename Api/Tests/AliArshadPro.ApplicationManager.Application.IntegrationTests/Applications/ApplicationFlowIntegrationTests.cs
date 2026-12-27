using AliArshadPro.ApplicationManager.Application.Applications.Commands;
using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Applications.Queries;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Commands;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Commands;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Testing;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.IntegrationTests.Applications;

public class ApplicationFlowIntegrationTests
{
    [Fact]
    public async Task CreateServiceAndPermission_GetApplication_ReturnsNestedData()
    {
        using var database = new SqliteInMemoryDatabase();
        await using var context = TestDbContextFactory.Create(database.Connection);

        var applicationMapper = new ApplicationMapper();
        var serviceMapper = new ServiceMapper();
        var permissionMapper = new PermissionMapper();

        var createApplicationHandler = new CreateApplicationCommandHandler(context, applicationMapper);
        var createApplicationResponse = await createApplicationHandler.Handle(
            new CreateApplicationCommand(new CreateApplicationRequest { Title = "App" }),
            TestContext.Current.CancellationToken);

        createApplicationResponse.IsSuccess.Should().BeTrue();

        var applicationId = await context.Applications.Select(a => a.Id).SingleAsync(TestContext.Current.CancellationToken);

        var createServiceHandler = new CreateServiceCommandHandler(context, serviceMapper);
        var createServiceResponse = await createServiceHandler.Handle(
            new CreateServiceCommand(new CreateServiceRequest
            {
                ApplicationId = applicationId,
                Title = "Service"
            }),
            TestContext.Current.CancellationToken);

        createServiceResponse.IsSuccess.Should().BeTrue();

        var serviceId = await context.Services.Select(s => s.Id).SingleAsync(TestContext.Current.CancellationToken);

        var createPermissionHandler = new CreatePermissionCommandHandler(context, permissionMapper);
        var createPermissionResponse = await createPermissionHandler.Handle(
            new CreatePermissionCommand(new CreatePermissionRequest
            {
                Name = "Read",
                ServiceId = serviceId,
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get
            }),
            TestContext.Current.CancellationToken);

        createPermissionResponse.IsSuccess.Should().BeTrue();

        var queryHandler = new GetApplicationQueryHandler(context, applicationMapper, serviceMapper, permissionMapper);
        var result = await queryHandler.Handle(new GetApplicationQuery(applicationId), TestContext.Current.CancellationToken);

        result.IsSuccess.Should().BeTrue();
        result.Result.Services.Should().HaveCount(1);
        result.Result.Services.Single().Permissions.Should().HaveCount(1);
        result.Result.Services.Single().Permissions.Single().Name.Should().Be("Read");
    }
}
