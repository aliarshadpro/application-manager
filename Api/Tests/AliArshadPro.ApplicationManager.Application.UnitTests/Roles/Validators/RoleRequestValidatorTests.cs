using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Validators;

public class RoleRequestValidatorTests
{
    [Fact]
    public void CreateValidator_WhenInvalid_ReturnsErrors()
    {
        var validator = new CreateRoleRequestValidator();
        var request = new CreateRoleRequest { Name = string.Empty, TenantId = Guid.Empty };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
        result.Errors.Should().Contain(e => e.PropertyName == "TenantId");
    }

    [Fact]
    public void CreateValidator_WhenNameTooLong_ReturnsError()
    {
        var validator = new CreateRoleRequestValidator();
        var request = new CreateRoleRequest { Name = "ABC", TenantId = Guid.NewGuid() };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void UpdateValidator_WhenIdMissing_ReturnsError()
    {
        var validator = new UpdateRoleRequestValidator();
        var request = new UpdateRoleRequest { Id = Guid.Empty, Name = "AB", TenantId = Guid.NewGuid() };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact]
    public void UpdateValidator_WhenValid_ReturnsSuccess()
    {
        var validator = new UpdateRoleRequestValidator();
        var request = new UpdateRoleRequest { Id = Guid.NewGuid(), Name = "AB", TenantId = Guid.NewGuid() };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
