using AliArshadPro.ApplicationManager.Application.Applications.Dto;
using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Permissions.Dto;
using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Application.Services.Dto;
using AliArshadPro.ApplicationManager.Application.SubscriptionPlans.Dto;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Mappings;

public class MapperTests
{
    [Fact]
    public void ApplicationMapper_MapsRequestsAndDto()
    {
        var mapper = new ApplicationMapper();
        var application = new Domain.Entities.Application { Id = Guid.NewGuid(), Title = "App" };

        var dto = mapper.ApplicationToApplicationDto(application);
        dto.Title.Should().Be("App");

        var created = mapper.CreateApplicationRequestToApplication(new CreateApplicationRequest { Title = "Create" });
        created.Title.Should().Be("Create");

        var updated = mapper.UpdateApplicationRequestToApplication(new UpdateApplicationRequest { Id = Guid.NewGuid(), Title = "Update" });
        updated.Title.Should().Be("Update");

        var dtoToEntity = mapper.ApplicationDtoToApplication(new ApplicationDto { Id = Guid.NewGuid(), Title = "Dto" });
        dtoToEntity.Title.Should().Be("Dto");
    }

    [Fact]
    public void ServiceMapper_MapsRequestsAndDto()
    {
        var mapper = new ServiceMapper();
        var service = new Service { Id = Guid.NewGuid(), Title = "Service", ApplicationId = Guid.NewGuid() };

        var dto = mapper.ServiceToServiceDto(service);
        dto.Title.Should().Be("Service");
        dto.ApplicationId.Should().Be(service.ApplicationId);

        var created = mapper.CreateServiceRequestToService(new CreateServiceRequest { Title = "Create", ApplicationId = service.ApplicationId });
        created.Title.Should().Be("Create");
        created.ApplicationId.Should().Be(service.ApplicationId);

        var updated = mapper.UpdateServiceRequestToService(new UpdateServiceRequest { Id = Guid.NewGuid(), Title = "Update", ApplicationId = service.ApplicationId });
        updated.Title.Should().Be("Update");
        updated.ApplicationId.Should().Be(service.ApplicationId);

        var dtoToEntity = mapper.ServiceDtoToService(new ServiceDto { Id = Guid.NewGuid(), Title = "Dto", ApplicationId = service.ApplicationId });
        dtoToEntity.Title.Should().Be("Dto");
        dtoToEntity.ApplicationId.Should().Be(service.ApplicationId);
    }

    [Fact]
    public void PermissionMapper_MapsRequestsAndDto()
    {
        var mapper = new PermissionMapper();
        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = "Read",
            Value = "permissions.read",
            ApiEndpoint = "/permissions",
            HttpVerb = HttpVerbs.Get,
            ServiceId = Guid.NewGuid()
        };

        var dto = mapper.PermissionToPermissionDto(permission);
        dto.Name.Should().Be("Read");
        dto.Value.Should().Be("permissions.read");
        dto.ApiEndpoint.Should().Be("/permissions");
        dto.HttpVerb.Should().Be(HttpVerbs.Get);

        var created = mapper.CreatePermissionRequestToPermission(new CreatePermissionRequest
        {
            Name = "Create",
            Value = "permissions.create",
            ApiEndpoint = "/create",
            HttpVerb = HttpVerbs.Post,
            ServiceId = permission.ServiceId
        });
        created.Name.Should().Be("Create");
        created.HttpVerb.Should().Be(HttpVerbs.Post);

        var updated = mapper.UpdatePermissionRequestToPermission(new UpdatePermissionRequest
        {
            Id = Guid.NewGuid(),
            Name = "Update",
            Value = "permissions.update",
            ApiEndpoint = "/update",
            HttpVerb = HttpVerbs.Put,
            ServiceId = permission.ServiceId
        });
        updated.Name.Should().Be("Update");
        updated.HttpVerb.Should().Be(HttpVerbs.Put);

        var dtoToEntity = mapper.PermissionDtoToPermission(new PermissionDto
        {
            Id = Guid.NewGuid(),
            Name = "Dto",
            Value = "permissions.dto",
            ApiEndpoint = "/dto",
            HttpVerb = HttpVerbs.Get,
            ServiceId = permission.ServiceId
        });
        dtoToEntity.Name.Should().Be("Dto");
        dtoToEntity.ApiEndpoint.Should().Be("/dto");
    }

    [Fact]
    public void RoleMapper_MapsRequestsAndDto()
    {
        var mapper = new RoleMapper();
        var role = new ApplicationRole { Id = Guid.NewGuid(), Name = "Admin", TenantId = Guid.NewGuid() };

        var dto = mapper.ApplicationRoleToRoleDto(role);
        dto.Name.Should().Be("Admin");

        var created = mapper.CreateRoleRequestToApplicationRole(new CreateRoleRequest
        {
            Name = "Create",
            TenantId = role.TenantId,
            PermissionIds = []
        });
        created.Name.Should().Be("Create");
        created.TenantId.Should().Be(role.TenantId);

        var updated = mapper.UpdateRoleRequestToApplicationRole(new UpdateRoleRequest
        {
            Id = Guid.NewGuid(),
            Name = "Update",
            TenantId = role.TenantId,
            PermissionIds = []
        });
        updated.Name.Should().Be("Update");

        var dtoToEntity = mapper.RoleDtoToApplicationRole(new RoleDto { Id = Guid.NewGuid(), Name = "Dto", TenantId = role.TenantId });
        dtoToEntity.Name.Should().Be("Dto");
        dtoToEntity.TenantId.Should().Be(role.TenantId);
    }

    [Fact]
    public void TenantMapper_MapsRequestsAndDto()
    {
        var mapper = new TenantMapper();
        var tenant = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Tenant", Url = "https://tenant.local" };

        var dto = mapper.TenantToTenantDto(tenant);
        dto.OrganizationName.Should().Be("Tenant");

        var created = mapper.CreateTenantRequestToTenant(new CreateTenantRequest { OrganizationName = "Create", Url = "https://create" });
        created.OrganizationName.Should().Be("Create");
        created.Url.Should().Be("https://create");

        var updated = mapper.UpdateTenantRequestToTenant(new UpdateTenantRequest { Id = Guid.NewGuid(), OrganizationName = "Update", Url = "https://update" });
        updated.OrganizationName.Should().Be("Update");

        var dtoToEntity = mapper.TenantDtoToTenant(new TenantDto { Id = Guid.NewGuid(), OrganizationName = "Dto", Url = "https://dto.local" });
        dtoToEntity.OrganizationName.Should().Be("Dto");
        dtoToEntity.Url.Should().Be("https://dto.local");
    }

    [Fact]
    public void SubscriptionPlanMapper_MapsRequestsAndDto()
    {
        var mapper = new Application.Mappings.SubscriptionPlanMapper();
        var plan = new SubscriptionPlan { Id = Guid.NewGuid(), Title = "Plan" };

        var dto = mapper.SubscriptionPlanToSubscriptionPlanDto(plan);
        dto.Title.Should().Be("Plan");

        var created = mapper.CreateSubscriptionPlanRequestToSubscriptionPlan(new CreateSubscriptionPlanRequest
        {
            Title = "Create",
            ServiceIds = []
        });
        created.Title.Should().Be("Create");

        var updated = mapper.UpdateSubscriptionPlanRequestToSubscriptionPlan(new UpdateSubscriptionPlanRequest
        {
            Id = Guid.NewGuid(),
            Title = "Update",
            ServiceIds = []
        });
        updated.Title.Should().Be("Update");

        var dtoToEntity = mapper.SubscriptionPlanDtoToSubscriptionPlan(new SubscriptionPlanDto { Id = Guid.NewGuid(), Title = "Dto" });
        dtoToEntity.Title.Should().Be("Dto");
    }

    [Fact]
    public void ClusterMapper_MapsRequestsAndDto()
    {
        var mapper = new ClusterMapper();
        var cluster = new Cluster { Id = Guid.NewGuid(), Name = "Cluster", DestinationAddress = "http://svc", ExposeSwagger = true };

        var dto = mapper.ClusterToClusterDto(cluster);
        dto.Name.Should().Be("Cluster");
        dto.DestinationAddress.Should().Be("http://svc");
        dto.ExposeSwagger.Should().BeTrue();

        var created = mapper.CreateClusterRequestToCluster(new CreateClusterRequest { Name = "Create", DestinationAddress = "http://create" });
        created.Name.Should().Be("Create");
        created.DestinationAddress.Should().Be("http://create");

        var updated = mapper.UpdateClusterRequestToCluster(new UpdateClusterRequest { Id = Guid.NewGuid(), Name = "Update", DestinationAddress = "http://update" });
        updated.Name.Should().Be("Update");

        var dtoToEntity = mapper.ClusterDtoToClusterDto(new ClusterDto { Id = Guid.NewGuid(), Name = "Dto", DestinationAddress = "http://dto" });
        dtoToEntity.Name.Should().Be("Dto");
        dtoToEntity.DestinationAddress.Should().Be("http://dto");
    }
}
