using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Tenants.Commands;
using AliArshadPro.ApplicationManager.Application.Tenants.Dto;
using AliArshadPro.ApplicationManager.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Tenants.Commands;

public class TenantCommandHandlerTests
{
    [Fact]
    public async Task CreateTenant_CreatesTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new CreateTenantCommandHandler(context, new TenantMapper());
            var request = new CreateTenantRequest { OrganizationName = "Tenant", Url = "https://tenant.local" };

            var response = await handler.Handle(new CreateTenantCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var created = await context.Tenants.SingleAsync(t => t.OrganizationName == "Tenant", TestContext.Current.CancellationToken);
            created.Url.Should().Be("https://tenant.local");
        }
    }

    [Fact]
    public async Task UpdateTenant_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new UpdateTenantCommandHandler(context, new TenantMapper());
            var request = new UpdateTenantRequest { Id = Guid.NewGuid(), OrganizationName = "Tenant", Url = "https://tenant.local" };

            var response = await handler.Handle(new UpdateTenantCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
            response.Message.Should().Be("Tenant not found");
        }
    }

    [Fact]
    public async Task UpdateTenant_WhenFound_UpdatesTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenant = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Old", Url = "https://old" };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            context.ChangeTracker.Clear();

            var handler = new UpdateTenantCommandHandler(context, new TenantMapper());
            var request = new UpdateTenantRequest { Id = tenant.Id, OrganizationName = "New", Url = "https://new" };

            var response = await handler.Handle(new UpdateTenantCommand(request), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            var updated = await context.Tenants.SingleAsync(t => t.Id == tenant.Id, TestContext.Current.CancellationToken);
            updated.OrganizationName.Should().Be("New");
        }
    }

    [Fact]
    public async Task DeleteTenant_WhenNotFound_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var handler = new DeleteTenantCommandHandler(context);

            var response = await handler.Handle(new DeleteTenantCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
        }
    }

    [Fact]
    public async Task DeleteTenant_WhenDefault_ReturnsFailure()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenant = new Tenant { Id = Guid.NewGuid(), OrganizationName = "default", Url = "https://default" };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            context.ChangeTracker.Clear();

            var handler = new DeleteTenantCommandHandler(context);

            var response = await handler.Handle(new DeleteTenantCommand(tenant.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeFalse();
        }
    }

    [Fact]
    public async Task DeleteTenant_WhenFound_DeletesTenant()
    {
        using var context = TestDbContextFactory.Create(out var connection);
        using (connection)
        {
            var tenant = new Tenant { Id = Guid.NewGuid(), OrganizationName = "Tenant", Url = "https://tenant" };
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);
            context.ChangeTracker.Clear();

            var handler = new DeleteTenantCommandHandler(context);

            var response = await handler.Handle(new DeleteTenantCommand(tenant.Id), TestContext.Current.CancellationToken);

            response.IsSuccess.Should().BeTrue();
            (await context.Tenants.AnyAsync(t => t.Id == tenant.Id, TestContext.Current.CancellationToken)).Should().BeFalse();
        }
    }
}
