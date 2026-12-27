using AliArshadPro.ApplicationManager.Application.Mappings;
using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Enums;
using AliArshadPro.ApplicationManager.Common.Interfaces.Authentication;
using AliArshadPro.ApplicationManager.Common.Interfaces.Tenant;
using AliArshadPro.ApplicationManager.Domain.Entities;
using AliArshadPro.ApplicationManager.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace AliArshadPro.ApplicationManager.Application.UnitTests.Roles.Commands;

/// <summary>
/// Tests for CreateRoleCommandWithRollback to verify rollback functionality
/// </summary>
public class CreateRoleCommandWithRollbackHandlerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly SqliteConnection _connection;
    private readonly Mock<RoleManager<ApplicationRole>> _roleManagerMock;
    private readonly Mock<ITenantService> _tenantServiceMock;
    private readonly Mock<ILogger<CreateRoleCommandWithRollbackHandler>> _loggerMock;
    private readonly ILoggerFactory _loggerFactory;
    private readonly CreateRoleCommandWithRollbackHandler _handler;

    public CreateRoleCommandWithRollbackHandlerTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        var services = new ServiceCollection()
            .AddSingleton<ICurrentUserService>(new TestCurrentUserService())
            .BuildServiceProvider();

        _context = new ApplicationDbContext(options, services);
        _context.Database.EnsureCreated();

        // Setup mocks
        _roleManagerMock = new Mock<RoleManager<ApplicationRole>>(
            Mock.Of<IRoleStore<ApplicationRole>>(),
            Array.Empty<IRoleValidator<ApplicationRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<ILogger<RoleManager<ApplicationRole>>>());
        _tenantServiceMock = new Mock<ITenantService>();
        _loggerMock = new Mock<ILogger<CreateRoleCommandWithRollbackHandler>>();
        _loggerFactory = LoggerFactory.Create(builder => { });

        // Setup tenant service
        _tenantServiceMock.Setup(x => x.TenantId).Returns(Guid.NewGuid());

        // Create handler
        _handler = new CreateRoleCommandWithRollbackHandler(
            _roleManagerMock.Object,
            _context,
            _tenantServiceMock.Object,
            new RoleMapper(),
            _loggerMock.Object,
            _loggerFactory);
    }

    [Fact]
    public async Task Handle_SuccessfulRoleCreation_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CreateRoleCommandWithRollback(new CreateRoleRequest
        {
            Name = "TestRole",
            PermissionIds = new List<Guid>()
        });

        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationRole>()))
                       .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _handler.Handle(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Role created successfully with all permissions assigned.", result.Message);
        
        // Verify role creation was called
        _roleManagerMock.Verify(x => x.CreateAsync(It.Is<ApplicationRole>(r => r.Name == "TestRole")), Times.Once);
    }

    [Fact]
    public async Task Handle_RoleCreationFails_ShouldReturnFailure()
    {
        // Arrange
        var request = new CreateRoleCommandWithRollback(new CreateRoleRequest
        {
            Name = "TestRole",
            PermissionIds = new List<Guid>()
        });

        var identityError = new IdentityError { Description = "Role name already exists" };
        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationRole>()))
                       .ReturnsAsync(IdentityResult.Failed(identityError));

        // Act
        var result = await _handler.Handle(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Role name already exists", result.Message);
        
        // Verify role creation was called
        _roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationRole>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MissingPermissions_ShouldRollbackRoleCreation()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var request = new CreateRoleCommandWithRollback(new CreateRoleRequest
        {
            Name = "TestRole",
            PermissionIds = new List<Guid> { permissionId }
        });

        ApplicationRole? createdRole = null;
        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationRole>()))
            .Callback<ApplicationRole>(role => createdRole = role)
            .ReturnsAsync(IdentityResult.Success);

        _roleManagerMock.Setup(x => x.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync(() => createdRole);

        _roleManagerMock.Setup(x => x.DeleteAsync(It.IsAny<ApplicationRole>()))
                       .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _handler.Handle(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Some permissions not found", result.Message);
        
        // Verify role creation was called
        _roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationRole>()), Times.Once);
        // Verify rollback delete was attempted
        _roleManagerMock.Verify(x => x.DeleteAsync(It.IsAny<ApplicationRole>()), Times.Once);
    }

    [Fact]
    public async Task Handle_PermissionsProvidedAndFound_ShouldReturnSuccess()
    {
        // Arrange
        var permissionId = Guid.NewGuid();
        var request = new CreateRoleCommandWithRollback(new CreateRoleRequest
        {
            Name = "TestRole",
            PermissionIds = new List<Guid> { permissionId }
        });

        var application = new Domain.Entities.Application
        {
            Id = Guid.NewGuid(),
            Title = "Test Application"
        };
        var service = new Service
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            Title = "Test Service"
        };
        var permission = new Permission
        {
            Id = permissionId,
            Name = "TestPermission",
            ServiceId = service.Id,
            Value = "test.permission",
            ApiEndpoint = "/test",
            HttpVerb = HttpVerbs.Get
        };
        _context.Applications.Add(application);
        _context.Services.Add(service);
        _context.Permissions.Add(permission);
        await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Role creation succeeds
        _roleManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationRole>()))
                       .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _handler.Handle(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        
        // Verify role creation was called
        _roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationRole>()), Times.Once);
    }

    public void Dispose()
    {
        _context?.Dispose();
        _connection?.Dispose();
    }

    private sealed class TestCurrentUserService : ICurrentUserService
    {
        public Guid UserId { get; } = Guid.NewGuid();
        public bool IsAuthenticated => true;
    }
}
