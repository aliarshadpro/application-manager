using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Validators;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Tenants.Validators;

public class TenantRequestValidatorTests
{
    [Fact]
    public void CreateTenant_WhenMissingFields_ReturnsErrors()
    {
        var validator = new CreateTenantRequestValidator();
        var result = validator.Validate(new CreateTenantRequest { OrganizationName = "", Url = "" });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateTenant_WhenMissingId_ReturnsError()
    {
        var validator = new UpdateTenantRequestValidator();
        var result = validator.Validate(new UpdateTenantRequest { Id = Guid.Empty, OrganizationName = "Tenant", Url = "https://tenant.local" });

        result.IsValid.Should().BeFalse();
    }
}
