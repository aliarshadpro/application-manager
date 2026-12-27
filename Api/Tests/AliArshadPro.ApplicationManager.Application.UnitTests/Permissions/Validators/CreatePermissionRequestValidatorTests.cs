using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Validators;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Validators;

public class CreatePermissionRequestValidatorTests
{
    [Fact]
    public async Task Validate_MissingFields_ReturnsErrors()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new CreatePermissionRequestValidator(context);
            var request = new CreatePermissionRequest
            {
                Name = "",
                ServiceId = Guid.Empty,
                Value = "",
                ApiEndpoint = "",
                HttpVerb = (HttpVerbs)999
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().NotBeEmpty();
        }
    }

    [Fact]
    public async Task Validate_ServiceDoesNotExist_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var validator = new CreatePermissionRequestValidator(context);
            var request = new CreatePermissionRequest
            {
                Name = "Read",
                ServiceId = Guid.NewGuid(),
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(error => error.ErrorMessage == "The specified service does not exist.");
        }
    }

    [Fact]
    public async Task Validate_ValidRequest_Passes()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "Test App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = application.Id, Title = "Test Service" };
            context.Applications.Add(application);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new CreatePermissionRequestValidator(context);
            var request = new CreatePermissionRequest
            {
                Name = "Read",
                ServiceId = service.Id,
                Value = "permissions.read",
                ApiEndpoint = "/permissions",
                HttpVerb = HttpVerbs.Get
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeTrue();
        }
    }
}
