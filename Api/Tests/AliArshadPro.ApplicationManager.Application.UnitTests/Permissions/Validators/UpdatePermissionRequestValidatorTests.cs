using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Permissions.Validators;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Permissions.Validators;

public class UpdatePermissionRequestValidatorTests
{
    [Fact]
    public async Task UpdateValidator_WhenIdMissing_ReturnsError()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var app = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };
            var service = new Service { Id = Guid.NewGuid(), ApplicationId = app.Id, Title = "Service" };
            context.Applications.Add(app);
            context.Services.Add(service);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var validator = new UpdatePermissionRequestValidator(context);
            var request = new UpdatePermissionRequest
            {
                Id = Guid.Empty,
                Name = "Permission",
                Value = "perm",
                ApiEndpoint = "/perm",
                ServiceId = service.Id,
                HttpVerb = HttpVerbs.Get
            };

            var result = await validator.ValidateAsync(request, TestContext.Current.CancellationToken);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Permission ID is required.");
        }
    }
}
